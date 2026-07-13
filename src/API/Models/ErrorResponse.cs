namespace BookApi.API.Models;

public class ErrorResponse
{
    public int Status { get; set; }

    public string Message { get; set; } = "";
}