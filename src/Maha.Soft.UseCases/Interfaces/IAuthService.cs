namespace Maha.Soft.UseCases.Interfaces;

public interface IAuthService
{
    Task<bool> RegisterAsync(string email, string password,CancellationToken cancellationToken);
    Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken);
}