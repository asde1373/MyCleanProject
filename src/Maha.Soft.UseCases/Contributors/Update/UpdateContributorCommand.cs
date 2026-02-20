using Maha.Soft.Core.ContributorAggregate;

namespace Maha.Soft.UseCases.Contributors.Update;

public record UpdateContributorCommand(ContributorId ContributorId, ContributorName NewName) : ICommand<Result<ContributorDto>>;
