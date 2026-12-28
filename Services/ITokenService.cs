using TaskManagement.API.Models;

namespace TaskManagement.API.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}
