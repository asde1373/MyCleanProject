using System.ComponentModel.DataAnnotations;
using Maha.Soft.Web.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Maha.Soft.Web.Users;

public class Register(IMediator  mediator):Endpoint<RegisterRequest,Results<Created<RegisterResponse>,ValidationProblem,ProblemHttpResult>>
{
    private readonly IMediator _mediator = mediator;
    public override void Configure()
    {
        Post(RegisterRequest.Route);
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create a new contributor";
            s.Description = "Creates a new contributor with the provided name. The contributor name must be between 2 and 100 characters long.";
            s.ExampleRequest = new RegisterRequest() { UserName = "John123",Password = "****"};
            s.ResponseExamples[201] = new RegisterResponse(true);

            // Document possible responses
            s.Responses[201] = "Contributor created successfully";
            s.Responses[400] = "Invalid input data - validation errors";
            s.Responses[500] = "Internal server error";
        });

        // Add tags for API grouping
        Tags("User");

        // Add additional metadata
        Description(builder => builder
            .Accepts<RegisterRequest>("application/json")
            .Produces<RegisterResponse>(201, "application/json")
            .ProducesProblem(400)
            .ProducesProblem(500));
    }

    public override async Task<Results<Created<RegisterResponse>, ValidationProblem, ProblemHttpResult>> ExecuteAsync(RegisterRequest req, CancellationToken ct)
    {
       var result =await _mediator.Send(new RegisterCommand(req.UserName,req.Password),ct);
       return result.ToCreatedResult(id => "/Login", id => new RegisterResponse(result));
    }
}
public class RegisterRequest
{
    public const string Route = "/Register";

    [Required]
    public string UserName { get; set; } = String.Empty;
    [Required]
    public string Password { get; set; } = String.Empty;
}
public class RegisterResponse(bool result)
{
    
    public string Result { get; set; } = result ? "success" : "error";
}