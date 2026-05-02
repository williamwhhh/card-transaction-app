namespace CardApi.Application.Common;

public sealed class ValidationException(string message) : Exception(message);
