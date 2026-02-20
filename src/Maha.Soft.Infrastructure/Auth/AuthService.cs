using Maha.Soft.Infrastructure.Identity;
using Maha.Soft.UseCases.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Maha.Soft.Infrastructure.Auth;

public class AuthService:IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _config;
    public AuthService(UserManager<AppUser> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    public async Task<bool> RegisterAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = new AppUser
        {
            UserName = email,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return false;           //throw new Exception("Register failed");
        return true;
    }

    public async Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            throw new Exception("Invalid credentials");

        if (!await _userManager.CheckPasswordAsync(user, password))
            throw new Exception("Invalid credentials");

        return JwtTokenGenerator.Generate(user, _config);
    }
}