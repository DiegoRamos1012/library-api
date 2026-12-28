using System.Text;
using Library.Api.Common.Utils;
using Library.Api.Config.Security;
using Library.Api.Data;
using Library.Api.Data.Seed;
using Library.Api.Modules.Auth.Services;
using Library.Api.Modules.Books.Repositories;
using Library.Api.Modules.Books.Services;
using Library.Api.Modules.Users.Repositories;
using Library.Api.Modules.Users.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()!;

// Configuração da API
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters
            .Add(new OptionalJsonConverterFactory());
    });

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

// Registro de serviços
builder.Services.AddScoped<ManagerSeeder>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Library API", Version = "v1" });
    options.SchemaFilter<OptionalSchemaFilter>();
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.Secret))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

using (var scope = app.Services.CreateScope()) // CreateScope abre um escopo manual apenas para uso do Seeder
{
    var seeder = scope.ServiceProvider.GetRequiredService<ManagerSeeder>();
    await seeder.SeedAsync();
}

// Configuração de pipeline e ativação
if (app.Environment.IsDevelopment())
{
    app.UseStaticFiles();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API v1");
        options.InjectStylesheet("/swagger-ui/dark.css");
    });

    app.Lifetime.ApplicationStarted.Register(() =>
    {
        foreach (var address in app.Urls)
            app.Logger.LogInformation("Swagger UI: {SwaggerUrl}", $"{address.TrimEnd('/')}/swagger");
    });
}

app.UseAuthentication(); // Descobre o usuário
app.UseAuthorization(); // Decide o que o usuário pode fazer
app.MapControllers(); // Acesso aos controllers

app.Run();