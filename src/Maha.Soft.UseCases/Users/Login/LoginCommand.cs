namespace Maha.Soft.UseCases.Users.Login;

public record LoginCommand(string Email, string Password,CancellationToken cancellationToken):ICommand<Result<string>>;