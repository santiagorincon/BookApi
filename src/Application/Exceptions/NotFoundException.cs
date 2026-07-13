using System.Net;

namespace BookApi.Application.Exceptions;

public class NotFoundException : AppException
{
    public override int StatusCode => (int)HttpStatusCode.NotFound;

    public NotFoundException(string message)
        : base(message)
    {
    }
}