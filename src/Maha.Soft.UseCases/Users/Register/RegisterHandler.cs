using Maha.Soft.UseCases.Interfaces;

namespace Maha.Soft.UseCases.Users.Register;

public class RegisterHandler:ICommandHandler<RegisterCommand,Result<bool>>
{
    private readonly IAuthService _authService;

    public RegisterHandler(IAuthService authService)
    {
        _authService = authService;
    }


    public async ValueTask<Result<bool>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
      var reualt= await _authService.RegisterAsync(command.Email, command.Password,cancellationToken);
        return reualt;
    }
   
}