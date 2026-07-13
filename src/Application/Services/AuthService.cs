using BookApi.Application.DTOs.Auth;
using BookApi.Application.Exceptions;
using BookApi.Application.Interfaces;
using BookApi.Domain.Entities;
using BookApi.Domain.Interfaces;

namespace BookApi.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        if (await _userRepository.UsernameExistsAsync(username))
            throw new BadRequestException("Username already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Username = username,
            PasswordHash = _passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByUsernameAsync(username);

        if (user is null)
            throw new UnauthorizedException("Invalid username or password.");

        var validPassword = _passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!validPassword)
            throw new UnauthorizedException("Invalid username or password.");

        user.LastLogin = DateTime.UtcNow;

        await _userRepository.SaveChangesAsync();

        return new LoginResponse
        {
            Token = _jwtService.GenerateToken(user),
            Expiration = DateTime.UtcNow.AddMinutes(60)
        };
    }
}