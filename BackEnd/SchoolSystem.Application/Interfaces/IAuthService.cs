using System.Threading.Tasks;

namespace SchoolSystem.Application.Interfaces;

public interface IAuthService
{
    string GenerateJwtToken(string username, string role);
    Task<string?> LoginAsync(string username, string password);
    Task<bool> RegisterAsync(string username, string password, string roleName);
}
