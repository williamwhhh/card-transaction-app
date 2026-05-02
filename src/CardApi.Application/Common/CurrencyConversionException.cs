namespace CardApi.Application.Common;

public sealed class CurrencyConversionException(string message) : Exception(message);
