using System.Net;

namespace BookApi.Application.Exceptions;

public class BadRequestException : AppException
{
    public override int StatusCode => (int)HttpStatusCode.BadRequest;

    public BadRequestException(string message)
        : base(message)
    {
    }
}