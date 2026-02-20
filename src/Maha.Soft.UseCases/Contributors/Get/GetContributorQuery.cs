using Maha.Soft.Core.ContributorAggregate;

namespace Maha.Soft.UseCases.Contributors.Get;

public record GetContributorQuery(ContributorId ContributorId) : IQuery<Result<ContributorDto>>;
