using System.ComponentModel.DataAnnotations;
using Maha.Soft.UseCases.Users.Login;
using Maha.Soft.Web.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Maha.Soft.Web.Users;

public class Login(IMediator mediator):Endpoint<LoginRequest,Results<Created<LoginResponse>,ValidationProblem,ProblemHttpResult>>
{
    private readonly IMediator _mediator = mediator;
    public override void Configure()
    {
        Post(LoginRequest.Route);
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create a new contributor";
            s.Description = "Creates a new contributor with the provided name. The contributor name must be between 2 and 100 characters long.";
            s.ExampleRequest = new LoginRequest() { UserName = "John123",Password = "****"};
            s.ResponseExamples[201] = new LoginResponse( "Bearere John Doe254545Fgrt25252#ewedsf!dfdf252525252525");

            // Document possible responses
            s.Responses[201] = "Contributor created successfully";
            s.Responses[400] = "Invalid input data - validation errors";
            s.Responses[500] = "Internal server error";
        });

        // Add tags for API grouping
        Tags("User");

        // Add additional metadata
        Description(builder => builder
            .Accepts<LoginRequest>("application/json")
            .Produces<LoginResponse>(201, "application/json")
            .ProducesProblem(400)
            .ProducesProblem(500));
    }

    public override async Task<Results<Created<LoginResponse>, ValidationProblem, ProblemHttpResult>> ExecuteAsync(LoginRequest req, CancellationToken ct)
    {
        var result=await _mediator.Send(new LoginCommand(req.UserName, req.Password,ct));
        return result.ToCreatedResult(id=>"/",id=>new LoginResponse(result));
    }
}
public class LoginRequest
{
    public const string Route = "/Login";

    [Required]
    public string UserName { get; set; } = String.Empty;
    [Required]
    public string Password { get; set; } = String.Empty;
}
public class LoginResponse(string token)
{
    
    public string Token { get; set; } = token;
}