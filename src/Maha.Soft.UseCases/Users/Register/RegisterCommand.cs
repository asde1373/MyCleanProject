

public record RegisterCommand(string Email, string Password):ICommand<Result<bool>>;
