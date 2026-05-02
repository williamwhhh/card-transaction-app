namespace CardApi.Domain.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message);
