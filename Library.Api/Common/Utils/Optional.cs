namespace Library.Api.Common.Utils;

public readonly record struct Optional<T>(bool IsSpecified, T? Value);