namespace Itau.UrlShortener.Domain.Exceptions;

public class UrlValidationException : Exception
{
    public UrlValidationException()
    {
    }

    public UrlValidationException(string? message) : base(message)
    {
    }
}