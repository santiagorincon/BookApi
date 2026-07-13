using BookApi.Domain.Entities;

namespace BookApi.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}