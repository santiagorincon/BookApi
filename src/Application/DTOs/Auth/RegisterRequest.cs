namespace BookApi.Application.DTOs.Auth;

public class RegisterRequest
{
    public string Name { get; set; } = "";

    public string Username { get; set; } = "";

    public string Password { get; set; } = "";
}