# Roadmap da Library API

Documento de guia pessoal. Marque os itens com `[x]` conforme terminar e cite o número do item ao pedir ajuda (por exemplo: "estou no item 3.2").

## 1. Como usar este documento

- Trabalhe **um item por vez**, na ordem. Cada item tem um "Pronto quando", que é o critério para marcar como feito.
- Escreva primeiro por conta própria e só depois peça revisão.
- Um commit por item, no padrão Conventional Commits: `feat(users): ...`, `test(users): ...`, `refactor(...)`, `docs(...)`, `chore(...)`.
- Ordem de construção em cada módulo: **entidade, configuração (Fluent API) e migration, repository, service, DTOs, controller, testes**.
- Um conceito novo por vez. Se um item parecer grande demais, quebre em partes menores antes de começar.
- Teste cada endpoint no Postman e confira os status esperados antes de marcar como feito.
- As regras de negócio de cada entidade e serviço estão na seção 3A. Cada regra tem um código (`RN-U1`, `RN-L3`...) que você pode citar em testes e commits.

## 2. Onde estamos

Stack: .NET 10, ASP.NET Core Web API (controllers), EF Core, PostgreSQL, JWT, bcrypt, xUnit.

Os módulos **Users** e **Auth** têm o essencial pronto. O projeto de testes existe e o primeiro teste de domínio roda. Os módulos Books, Members e Loans ainda não foram começados.

## 3. Decisões já tomadas (não reabrir sem um bom motivo)

**Arquitetura e código**

- Monolito modular por pastas: `Common`, `Config`, `Data` e `Modules/<Modulo>/{Domain, Dtos, Repositories, Services, Controllers}`. O projeto de testes espelha essa estrutura.
- Código, nomes, rotas, mensagens de erro, README e docs em **inglês**. Comentários e dados de exemplo do banco podem ficar em pt-BR.
- Domínio protegido: construtor privado, fábrica estática `Create`, propriedades `{ get; private set; }`, mudanças por métodos públicos da entidade, `DomainException` só no domínio.
- O service devolve `Result<T>`. Os erros têm códigos estáveis em MAIÚSCULAS_COM_UNDERSCORE (`USER_NOT_FOUND`), definidos em uma classe de erros por módulo.
- Os controllers herdam de `ApiControllerBase`, que traduz `ResultError` em `ProblemDetails` (`ToProblem`).
- Uma operação por endpoint e por DTO (`UpdateUserNameRequest`). O id do recurso vai na rota, nunca no corpo. Ids de outros recursos vão no corpo.
- Repository fino (interface e implementação sobre o `AppDbContext`), com `SaveChangesAsync()` sem parâmetro. Quem faz o change tracking é o `DbContext`.
- Tabelas configuradas com Fluent API (`IEntityTypeConfiguration`). Enums gravados como texto.
- Datas sempre em UTC, via `TimeProvider`. `CreatedAt` e `UpdatedAt` são preenchidos no `SaveChangesAsync`.
- Ids `Guid` (versão 7).

**Banco e infraestrutura**

- PostgreSQL, com código **neutro de banco**: nada específico de provedor fora de `Data/` (sem `ILike`, sem `FOR UPDATE`, sem `jsonb`, sem sequences).
- Segredos em User Secrets (guia em `user-secrets-setup.md`). Docker só quando a API estiver estruturada, e o `.env` entra junto com ele.
- Migrations com EF Core. Em produção: script idempotente ou bundle, nunca `Migrate()` no startup.

**Segurança**

- JWT (HS256) de vida curta, bcrypt enhanced com custo 12, papéis `Employee` e `Manager`, sistema fechado (sem cadastro público) e seed do primeiro `Manager` por configuração.
- Erro genérico no login (`AUTH_INVALID_CREDENTIALS`) para e-mail inexistente, conta inativa ou senha errada.

**Processo**

- Logs e monitoramento ficam para o fim.
- Entre várias opções, escolher o caminho mais simples que resolve o problema.

## 3A. Regras de negócio por entidade e serviço

Legenda:

- **[decidido]**: foi combinado nas conversas.
- **[proposta]**: sugestão ainda não decidida. Aceite, ajuste ou apague.
- Cada regra tem um código (`RN-U1`, `RN-L3`...) para citar em testes e commits.
- **Entidade**: regras que dependem só do próprio objeto. Ficam no domínio e lançam `DomainException`.
- **Service**: regras que dependem de outros dados ou do contexto. Ficam no service e devolvem `Result` de falha.

### Gerais (RN-G)

- **RN-G1** [decidido] Toda entidade herda de `BaseEntity`: `Id` (Guid v7), `CreatedAt` e `UpdatedAt` em UTC preenchidos automaticamente. `CreatedBy` e `UpdatedBy` entram na auditoria (item 1.5).
- **RN-G2** [decidido] Registros de negócio nunca são apagados de verdade (usuários, livros, membros e empréstimos): desativa-se, inativa-se ou cancela-se.
- **RN-G3** [decidido] Quatro camadas de defesa, cada uma com um papel: DTO (formato e tamanho), domínio (invariantes), service (regras que precisam de outros dados) e banco (constraints e índices únicos).
- **RN-G4** [decidido] Erros têm código estável em MAIÚSCULAS_COM_UNDERSCORE e mensagem em inglês. Status: 400 entrada inválida, 401 não autenticado, 403 sem permissão, 404 não encontrado, 409 conflito ou estado incompatível, 500 inesperado.
- **RN-G5** [decidido] "Agora" vem sempre do `TimeProvider`, em UTC.
- **RN-G6** [decidido] Senha, hash e CPF completo nunca aparecem em respostas nem em logs.
- **RN-G7** [proposta] Toda listagem é paginada, com `pageSize` máximo (100) e ordenação estável.

### Permissões

| Operação | Employee | Manager |
|---|---|---|
| Login | público | público |
| Criar, listar, ativar, desativar e renomear usuários | não | sim |
| Consultar um usuário por id | só a própria conta | sim |
| Trocar a própria senha | sim | sim |
| Consultar e listar livros | sim | sim |
| Criar, editar, ativar e desativar livros | não | sim |
| Cadastrar, editar e consultar membros | sim | sim |
| Suspender e inativar membros | não | sim |
| Registrar empréstimo e devolução | sim | sim |
| Cancelar empréstimo | não | sim |

As linhas de livros, membros e empréstimos são **[proposta]**. As de usuários são **[decidido]**.

### Users (RN-U)

**Entidade `User`**

- **RN-U1** [decidido] Nome, e-mail e hash da senha são obrigatórios. O usuário nasce ativo.
- **RN-U2** [decidido] Nome normalizado: palavras com inicial maiúscula e as partículas `de`, `da`, `do`, `das`, `dos` e `e` em minúsculo. E-mail sem espaços e em minúsculo.
- **RN-U3** [decidido] Usuário inativo não pode ter nome nem senha alterados. A única mudança permitida é reativar.
- **RN-U4** [decidido] Papéis possíveis: `Employee` e `Manager`.

**`UserService`**

- **RN-U5** [decidido] O e-mail é único (checagem no service e índice único no banco).
- **RN-U6** [decidido] Só `Manager` cria usuários. Não existe cadastro público. O primeiro `Manager` vem do seed e só é criado se a tabela estiver vazia.
- **RN-U7** [decidido] Toda operação sobre um usuário existente começa buscando o registro (`USER_NOT_FOUND`) e, quando altera dados, exige que ele esteja ativo (`USER_DEACTIVATED`).
- **RN-U8** [decidido] Desativar quem já está desativado devolve `USER_ALREADY_DEACTIVATED`. Reativar quem já está ativo devolve `USER_ALREADY_ACTIVE`.
- **RN-U9** [decidido] Trocar a própria senha: o id vem do token, a senha atual é obrigatória (`USER_INVALID_CURRENT_PASSWORD`) e a nova não pode ser igual à atual (`USER_SAME_PASSWORD`).
- **RN-U10** [decidido] Senha com 8 a 128 caracteres, guardada como hash bcrypt (custo 12, modo enhanced).
- **RN-U11** [proposta] Um `Manager` não pode desativar a própria conta, e nunca o último `Manager` ativo, para o sistema não ficar sem quem crie usuários.
- **RN-U12** [proposta] Trocar papel e trocar e-mail são operações próprias, só para `Manager`, e ninguém altera o próprio papel.
- **RN-U13** [proposta] Não existe `DELETE` de usuário.

### Auth (RN-A)

**`AuthService`**

- **RN-A1** [decidido] E-mail inexistente, conta inativa e senha errada devolvem o mesmo erro (`AUTH_INVALID_CREDENTIALS`, 401), para não revelar quais e-mails existem.
- **RN-A2** [decidido] O login normaliza o e-mail antes de buscar.
- **RN-A3** [decidido] O token JWT (HS256) leva `sub`, e-mail e papel, e vence em `Jwt:ExpirationMinutes`. A API valida emissor, público, validade e assinatura.
- **RN-A4** [decidido] Limitação conhecida: o token continua valendo até expirar, mesmo se a conta for desativada ou o papel mudar depois.
- **RN-A5** [decidido] `Jwt:Secret` tem pelo menos 32 caracteres e fica fora do repositório.
- **RN-A6** [proposta] Limite de tentativas no endpoint de login.

### Books (RN-B)

**Entidade `Book`**

- **RN-B1** [decidido] Título, autor e categoria são obrigatórios. Editora, descrição e ISBN são opcionais.
- **RN-B2** [decidido] Tamanhos: título 200, autor 200, editora 150, descrição 2000, categoria 100, ISBN 13 (só dígitos).
- **RN-B3** [decidido] `TotalCopies` nunca é negativo (domínio e `CHECK` no banco).
- **RN-B4** [decidido] Textos são aparados e normalizados. A categoria é texto livre, comparada sem diferenciar maiúsculas e sem `ILike`.
- **RN-B5** [decidido] Livro desativado (`IsActive` falso) não pode ser emprestado, mas o histórico de empréstimos continua. Não existe `DELETE` de livro.
- **RN-B6** [decidido] A disponibilidade não é armazenada: é `TotalCopies` menos os empréstimos ativos do livro.

**`BookService`**

- **RN-B7** [decidido] ISBN único quando informado (`BOOK_ISBN_ALREADY_EXISTS`).
- **RN-B8** [decidido] Não é possível reduzir `TotalCopies` abaixo do número de empréstimos ativos (vale depois que `Loans` existir).
- **RN-B9** [decidido] O campo `Version` é o token de concorrência: aumenta a cada empréstimo criado, e um conflito faz o service tentar de novo.
- **RN-B10** [proposta] Desativar um livro com empréstimos ativos é permitido, mas bloqueia novos empréstimos. As devoluções continuam funcionando.
- **RN-B11** [proposta] A listagem padrão esconde livros inativos, com filtro opcional para incluí-los.

### Members (RN-M)

**Entidade `Member`**

- **RN-M1** [decidido] `CardNumber` é gerado pelo sistema, único e imutável. É a identificação no balcão.
- **RN-M2** [decidido] Nome normalizado como no `User`. Telefone e e-mail são opcionais.
- **RN-M3** [decidido] CPF opcional. Quando informado: só 11 dígitos, dígitos verificadores válidos, único, mascarado nas respostas e nunca em log.
- **RN-M4** [decidido] Status possíveis: `Active`, `Suspended` e `Inactive`. Membro que não está `Active` não pode pegar livros.

**`MemberService`**

- **RN-M5** [decidido] CPF e e-mail únicos quando informados (`MEMBER_CPF_ALREADY_EXISTS` e `MEMBER_EMAIL_ALREADY_EXISTS`).
- **RN-M6** [decidido] Membro com empréstimo atrasado ou multa em aberto fica impedido de novos empréstimos.
- **RN-M7** [proposta] Esse impedimento é calculado na hora de emprestar (sem rotina agendada). O status `Suspended` guardado fica para suspensão manual do `Manager`.
- **RN-M8** [proposta] Não é possível inativar um membro com empréstimos ativos.
- **RN-M9** [proposta] `Members:RequireCpf` por configuração: biblioteca pública exige CPF, escola não.
- **RN-M10** [proposta] Não existe `DELETE` de membro. Em bibliotecas escolares, coletar o mínimo de dados (LGPD).

### Loans (RN-L)

**Entidade `Loan`**

- **RN-L1** [decidido] Status guardados: `Active`, `Returned` e `Cancelled`. Atraso **não** é status: é derivado (`ReturnedAt` vazio e `DueAt` vencido).
- **RN-L2** [decidido] Transições válidas: `Active` para `Returned` e `Active` para `Cancelled`. Nada sai de `Returned` nem de `Cancelled`.
- **RN-L3** [decidido] Cancelar exige motivo (até 300 caracteres).
- **RN-L4** [decidido] A multa é um valor `decimal(10,2)` gravado na devolução (`FineAmount`) e não muda depois, mesmo que a política mude.
- **RN-L5** [decidido] Não existe `DELETE` de empréstimo.

**`LoanService`**

- **RN-L6** [decidido] Para emprestar: o membro precisa estar `Active` e sem empréstimo atrasado, abaixo de `Loans:MaxActiveLoansPerMember`, e o livro precisa estar ativo e com exemplar disponível.
- **RN-L7** [decidido] `BorrowedAt` é o "agora" do servidor e `DueAt` é `BorrowedAt` mais `Loans:LoanPeriodDays`. O cliente nunca informa as datas.
- **RN-L8** [decidido] Devolução: só vale para empréstimo `Active` (`LOAN_ALREADY_RETURNED` caso contrário). Grava `ReturnedAt` e calcula a multa: dias de atraso vezes `Fines:DailyRate`. Taxa 0 ou sem atraso significa sem multa.
- **RN-L9** [decidido] Cancelamento só por `Manager`, com motivo, e só de empréstimo `Active`.
- **RN-L10** [decidido] Dois atendentes emprestando o último exemplar ao mesmo tempo: só um consegue, o outro recebe `LOAN_NO_COPIES_AVAILABLE`.
- **RN-L11** [decidido] Os campos de auditoria mostram qual funcionário registrou e qual devolveu.
- **RN-L12** [proposta] Um membro não pode ter dois empréstimos ativos do mesmo livro ao mesmo tempo.
- **RN-L13** [proposta] Atraso contado em dias corridos inteiros depois do vencimento, sem carência.
- **RN-L14** [proposta] Renovação de empréstimo e controle de pagamento da multa ficam fora do MVP. Se o pagamento entrar, a multa vira uma entidade `Fine` com status.

### Catálogo de erros (existentes e planejados)

Confira os textos exatos dos existentes no seu `UserErrors`, porque o `ToProblem` compara por texto.

| Código | HTTP | Quando |
|---|---|---|
| `USER_INVALID_INPUT` | 400 | Dado inválido vindo do domínio |
| `USER_SAME_PASSWORD` | 400 | Senha nova igual à atual |
| `USER_INVALID_CURRENT_PASSWORD` | 400 | Senha atual incorreta |
| `AUTH_INVALID_CREDENTIALS` | 401 | Login recusado |
| `USER_NOT_FOUND` | 404 | Usuário inexistente |
| `USER_EMAIL_ALREADY_EXISTS` | 409 | E-mail em uso |
| `USER_ALREADY_DEACTIVATED` | 409 | Desativar quem já está desativado |
| `USER_DEACTIVATED` | 409 | Alterar um usuário desativado |
| `USER_ALREADY_ACTIVE` (planejado) | 409 | Reativar quem já está ativo |
| `USER_CANNOT_DEACTIVATE_SELF` (planejado) | 409 | Manager desativando a si mesmo |
| `BOOK_NOT_FOUND`, `BOOK_ISBN_ALREADY_EXISTS`, `BOOK_INACTIVE`, `BOOK_COPIES_BELOW_ACTIVE_LOANS` (planejados) | 404 e 409 | Regras de livros |
| `MEMBER_NOT_FOUND`, `MEMBER_CPF_ALREADY_EXISTS`, `MEMBER_EMAIL_ALREADY_EXISTS`, `MEMBER_NOT_ACTIVE`, `MEMBER_HAS_ACTIVE_LOANS` (planejados) | 404 e 409 | Regras de membros |
| `LOAN_NOT_FOUND`, `LOAN_NO_COPIES_AVAILABLE`, `LOAN_LIMIT_REACHED`, `LOAN_MEMBER_HAS_OVERDUE`, `LOAN_ALREADY_RETURNED`, `LOAN_ALREADY_CANCELLED` (planejados) | 404 e 409 | Regras de empréstimos |

## 4. Fase 0: concluído

- [x] Solução criada no Rider, `Library.Api` em net10.0, estrutura de pastas definida
- [x] PostgreSQL local, EF Core, `AppDbContext`, Fluent API e primeira migration
- [x] `BaseEntity` com `Id`, `CreatedAt` e `UpdatedAt`, preenchidos no `SaveChangesAsync` com `TimeProvider`
- [x] Entidade `User` protegida (`Create`, `ChangeFullName`, `ChangePassword`, `Activate`, `Deactivate`)
- [x] `TextNormalizer`, `DomainException`, `Result<T>`, `ResultError`, `UserErrors`
- [x] `UserRepository`, `UserService` e `PasswordHasher` (bcrypt)
- [x] `ApiControllerBase` e `ToProblem`
- [x] Login com JWT (`AuthService`, `JwtTokenService`, `AuthController`) e validação do token
- [x] Autorização por papel e seed do primeiro `Manager`
- [x] Endpoints de usuário: criar, consultar por id, listar com paginação, atualizar nome, ativar, desativar e trocar a própria senha (`me/password`)
- [x] Guia de User Secrets (`user-secrets-setup.md` e versão pt-BR)
- [x] Projeto de testes criado, primeiro teste de domínio funcionando

## 5. Fase 1: fechar o módulo de usuários

### 1.1 Testes do domínio `User` (em andamento)
- [ ] `Create`: válido, nome e e-mail em branco, normalização
- [ ] `ChangePassword`: usuário inativo e hash em branco
- [ ] `ChangeFullName`: usuário inativo e nome em branco
- [ ] `Deactivate` seguido de `Activate`

Pronto quando: `dotnet test` verde e os testes em `Modules/Users/Domain/UserTests.cs`.

### 1.2 Testes do `TextNormalizer`
- [ ] Nomes com partículas, espaços extras e tudo em maiúsculas
- [ ] E-mail com espaços e maiúsculas
- [ ] Decidir o caso de nomes com hífen e apóstrofo (corrigir ou documentar)

Pronto quando: `Common/Utils/TextNormalizerTests.cs` usando `[Theory]` e `[InlineData]`.

### 1.3 Testes dos services (com repository falso)
- [ ] Adicionar o NSubstitute ao projeto de testes
- [ ] `AuthService`: login correto; e-mail inexistente, usuário inativo e senha errada devolvem o **mesmo** erro
- [ ] `UserService`: e-mail duplicado, id inexistente, desativar quem já está desativado, atualizar nome de usuário desativado, trocar senha (atual errada, nova igual à atual, sucesso)
- [ ] Verificar que o que vai para o repository é o **hash**, nunca a senha em texto

Pronto quando: os cenários acima passam e cada teste verifica uma coisa só.

### 1.4 Conferências pequenas do que já existe
- [ ] Paginação: teto no `pageSize`, `page` mínimo 1, `OrderBy` estável, `Skip` e `Take` no banco, total em consulta própria, `GET /users` só para `Manager`
- [ ] `GET /users/{id}`: apenas a própria conta ou `Manager` (`CanManageUser`)
- [ ] Validação por atributos nos DTOs (`CreateUserRequest`, `UpdateUserNameRequest`, `ChangePasswordRequest`)
- [ ] `Role` aceitar o nome em texto (`JsonStringEnumConverter`) ou documentar o uso dos números
- [ ] Actions sem o sufixo `Async` e códigos de erro como constantes compartilhadas
- [ ] `Manager` não pode desativar a própria conta (usar `CurrentUserId`)

Pronto quando: cada ponto verificado no Postman e coberto por teste quando for regra.

### 1.5 Auditoria: `CreatedBy` e `UpdatedBy`
- [ ] Colunas novas na `BaseEntity` e migration
- [ ] Preencher a partir do usuário logado (serviço que lê o id do token), no `SaveChangesAsync` ou em um interceptor
- [ ] Opcional: tabela `AuditLog` append-only (usuário, ação, entidade, data, valores antes e depois em texto JSON)

Pronto quando: ao criar ou alterar um registro logado, `CreatedBy` e `UpdatedBy` aparecem preenchidos.

### 1.6 Tratamento global de erros
- [ ] `IExceptionHandler` devolvendo 500 em `ProblemDetails`, sem vazar detalhes internos
- [ ] Violação do índice único (corrida de e-mail duplicado) vira 409
- [ ] Respostas 401 e 403 também em `ProblemDetails`

Pronto quando: nenhum erro inesperado devolve stack trace ou corpo fora do padrão.

### 1.7 Opcionais de usuários
- [ ] Reset de senha feito por `Manager` (`PATCH /users/{id}/password`)
- [ ] Limite de tentativas no login (`AddRateLimiter`)
- [ ] Refresh token
- [ ] Documentar a limitação do JWT: o token vale até expirar, mesmo se a conta for desativada

## 6. Fase 2: livros (`Books`)

Regras fechadas: `Book` é a obra no catálogo. A disponibilidade vem de `TotalCopies` menos os empréstimos ativos (sem tabela de exemplares no MVP). Regras detalhadas na seção 3A (`RN-B1` a `RN-B11`).

### 2.1 Entidade e persistência
- [ ] `Book` protegido: `Title`, `AuthorName`, `Isbn?`, `Publisher?`, `Description?`, `Category`, `TotalCopies`, `IsActive` e `Version` (token de concorrência)
- [ ] `BookConfiguration`: tamanhos (título 200, autor 200, ISBN 13, descrição 2000), ISBN único quando preenchido, `CHECK (TotalCopies >= 0)`
- [ ] Migration e `DbSet<Book>`
- [ ] Normalização de texto (título, autor e categoria) e ISBN só com dígitos

### 2.2 Camadas
- [ ] `IBookRepository` e `BookRepository` (busca por id, por ISBN, listagem filtrada)
- [ ] `BookErrors` e `BookService` (criar, atualizar, ativar, desativar, consultar, listar)
- [ ] DTOs por operação e `BookResponse`
- [ ] `BooksController`: `Manager` gerencia o acervo, `Employee` consulta

### 2.3 Busca e listagem
- [ ] Filtros por título, autor e categoria, sem diferenciar maiúsculas e **sem** `ILike` (comparação normalizada)
- [ ] Paginação com ordenação estável (reaproveitar o padrão de usuários)
- [ ] `GET /books/categories` com as categorias distintas

### 2.4 Testes
- [ ] Domínio e service de `Book`

Pronto quando: acervo completo gerenciável pela API e coberto por testes.

## 7. Fase 3: membros (`Members`)

Regras detalhadas na seção 3A (`RN-M1` a `RN-M10`).

### 3.1 Entidade e persistência
- [ ] `Member` protegido: `CardNumber`, `FullName`, `Email?`, `PhoneNumber?`, `Cpf?`, `Status` (`Active`, `Suspended`, `Inactive`, gravado como texto)
- [ ] `CardNumber` gerado pela aplicação, com índice único e nova tentativa em caso de conflito (neutro de banco)
- [ ] `Cpf` e `Email` únicos quando preenchidos; CPF só com 11 dígitos e dígitos verificadores válidos
- [ ] Migration

### 3.2 Camadas
- [ ] Repository, `MemberErrors` e `MemberService` (cadastrar, atualizar, suspender, reativar, inativar, consultar por id e por número da carteirinha)
- [ ] CPF mascarado nas respostas e **nunca** em log
- [ ] `MembersController` (`Employee` e `Manager` cadastram e consultam)
- [ ] Opcional: `Members:RequireCpf` por configuração (Options pattern)

### 3.3 Testes
- [ ] Validação de CPF, `CardNumber`, regras de status

Pronto quando: cadastro completo com identificação pela carteirinha e testes passando.

## 8. Fase 4: empréstimos (`Loans`)

Regras detalhadas na seção 3A (`RN-L1` a `RN-L14`).

### 4.1 Política em configuração (Options pattern)
- [ ] `Loans:LoanPeriodDays`, `Loans:MaxActiveLoansPerMember` e `Fines:DailyRate` (0 significa sem multa)

### 4.2 Entidade e persistência
- [ ] `Loan`: `MemberId`, `BookId`, `BorrowedAt`, `DueAt`, `ReturnedAt?`, `Status` (`Active`, `Returned`, `Cancelled`), `CancellationReason?`, `FineAmount?` (`decimal`, precisão 10,2)
- [ ] Chaves estrangeiras com `Restrict`, sem cascade
- [ ] Índices em `(BookId, Status)` e `(MemberId, Status)`
- [ ] **Nada de DELETE de empréstimo**: o cancelamento é um status com motivo
- [ ] Atraso é **derivado** (`ReturnedAt` nulo e `DueAt` vencido), não armazenado

### 4.3 Regras no service
- [ ] Membro precisa estar `Active` e abaixo do limite de empréstimos
- [ ] Livro ativo e com exemplar disponível (`TotalCopies` menos empréstimos `Active`)
- [ ] `DueAt` calculado pelo servidor, nunca vindo do cliente
- [ ] Devolução: grava `ReturnedAt` e calcula a multa na hora (snapshot)
- [ ] Cancelamento só por `Manager`, com motivo
- [ ] Empréstimo concorrente do último exemplar: `Version` do livro como token de concorrência e nova tentativa em conflito
- [ ] Regra cruzada: não reduzir `TotalCopies` abaixo dos empréstimos ativos

### 4.4 Endpoints
- [ ] `POST /loans` (ids do membro e do livro no corpo)
- [ ] `POST /loans/{id}/return`
- [ ] `POST /loans/{id}/cancel` (`Manager`)
- [ ] `GET /loans` com filtros (membro, livro, status, atrasados) e `GET /members/{id}/loans`

### 4.5 Testes
- [ ] Limite de empréstimos, livro sem exemplar, membro suspenso, cálculo de multa, devolução, cancelamento e o caso de concorrência

Pronto quando: ciclo completo emprestar, devolver, multar e cancelar funcionando e testado.

## 9. Fase 5: qualidade transversal

- [ ] Documentação da API com OpenAPI e Scalar (`Config/OpenApi`)
- [ ] `PagedResponse<T>` compartilhado entre os módulos
- [ ] Health checks
- [ ] Revisar o mapeamento `ToProblem` (extrair para um lugar único com os códigos como constantes)
- [ ] Revisar se há algo específico de PostgreSQL fora de `Data/`

## 10. Fase 6: Docker, CI e portabilidade de banco

### 6.1 Docker
- [ ] `Dockerfile` multi-stage (SDK para build, runtime do ASP.NET para execução) e `.dockerignore`
- [ ] `docker-compose.yaml` com PostgreSQL e a API, com healthcheck e volume
- [ ] `.env` e `env_example`, mapeando as chaves com dois underscores (`ConnectionStrings__Default`, `Jwt__Secret`, `Seed__Manager__Email`...)
- [ ] Estratégia de migration no container: script idempotente ou bundle

### 6.2 CI
- [ ] GitHub Actions: build e testes a cada push
- [ ] Verificação de arquivos sensíveis (`.env`) commitados
- [ ] Teste de fumaça com k6 (pasta `k6/`)
- [ ] Changelog com `cliff.toml` e `CHANGELOG.md`

### 6.3 Testes de integração
- [ ] `WebApplicationFactory` com banco real em container (Testcontainers)
- [ ] Cobrir 401, 403, 404, 409 e o fluxo de login

### 6.4 Independência de banco
- [ ] `Database:Provider` por configuração, com o registro isolado em `Data/`
- [ ] Segundo provedor (por exemplo SQL Server) com migrations separadas por provedor
- [ ] Rodar a mesma suíte de testes nos dois bancos

## 11. Fase 7: documentação do portfólio (em inglês)

- [ ] `README.md`: o que é, stack, diagrama de arquitetura (Mermaid), módulos, como rodar (local e Docker), tabela de endpoints, tabela de códigos de erro
- [ ] Seção de decisões e limitações conhecidas (autor e categoria como texto, token válido até expirar, exemplares como contador)
- [ ] `docs/` com os guias de User Secrets, coleção do Postman ou arquivos `.http`
- [ ] `AGENTS.md`
- [ ] Repositório `library-api`, com descrição e tópicos no GitHub

## 12. Fase 8: logs e monitoramento (no fim)

- [ ] `ILogger<T>` nos services, com mensagens de campos nomeados
- [ ] Nunca registrar senha, hash ou CPF
- [ ] Serilog ou OpenTelemetry, se fizer sentido

## 13. Depois da API: PDV desktop

Projeto separado: executável para Windows com interface embutida e **SQLite** com backup (via `VACUUM INTO` ou a API de backup do `Microsoft.Data.Sqlite`). Antes de começar, definir o framework de interface (WPF, Avalonia ou MAUI) e o escopo mínimo (vendas, produtos e caixa, sem fiscal).

## 14. Cola rápida de armadilhas

- 404 sem corpo depois de criar um controller: a aplicação ainda roda o build antigo. Pare e rode de novo.
- `Unable to resolve service for type ...`: faltou registrar a classe no `Program.cs`.
- `Cannot consume scoped service from singleton`: tudo que usa o `AppDbContext` precisa ser `Scoped`.
- User Secrets só carregam em ambiente `Development`. Chaves necessárias: `ConnectionStrings:Default`, `Jwt:Secret` e `Seed:Manager:FullName`, `Email` e `Password`.
- Datas sempre em UTC: o Npgsql rejeita `DateTime` que não seja UTC em `timestamptz`.
- Use sempre `SaveChangesAsync`: o `SaveChanges` sem Async não passa pelo hook das datas.
- Pacotes `Microsoft.EntityFrameworkCore.*` na mesma versão entre si.
- Bcrypt: escreva `BCrypt.Net.BCrypt` completo, sem `using BCrypt.Net`.
- Enums chegam como números no JSON, a menos que haja o conversor de texto.
- Um código de erro sem linha no `ToProblem` cai em 500, sem aviso.
- Claims do token: o `MapInboundClaims` e o nome lido (`sub` ou `NameIdentifier`) precisam combinar.
- Token emitido antes de uma mudança de papel ou de uma desativação continua valendo até expirar.
- No `psql`: banco com hífen pede aspas duplas (`"library-api"`), e colunas em PascalCase também (`"Email"`).
- Nome de action com sufixo `Async` é cortado pelo ASP.NET e quebra o `CreatedAtAction`.

## 15. Como retomar o contexto numa conversa nova

Cole este modelo, preenchendo os campos:

```
Projeto library-api (.NET 10, EF Core, PostgreSQL, JWT).
Estou no item X.Y do ROADMAP.md: <título do item>.
Já está feito: <o que você terminou>.
Quero: <revisar código | entender um conceito | próximo passo>.
Código: <cole os arquivos relevantes>
```

Cole também o trecho "Decisões já tomadas" se a conversa for muito diferente da anterior.
