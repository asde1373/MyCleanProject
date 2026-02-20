using Maha.Soft.UseCases.Interfaces;

namespace Maha.Soft.UseCases.Users.Login;

public class LoginHandler:ICommandHandler<LoginCommand,Result<string>>
{
    private readonly IAuthService _authService;

    public LoginHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async ValueTask<Result<string>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var reualt=await _authService.LoginAsync(command.Email, command.Password, cancellationToken);
        return reualt;
    }
    
}