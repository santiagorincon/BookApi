using System.Net;

namespace BookApi.Application.Exceptions;

public class UnauthorizedException : AppException
{
    public override int StatusCode => (int)HttpStatusCode.Unauthorized;

    public UnauthorizedException(string message)
        : base(message)
    {
    }
}