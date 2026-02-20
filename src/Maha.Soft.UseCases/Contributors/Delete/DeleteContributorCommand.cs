using Maha.Soft.Core.ContributorAggregate;

namespace Maha.Soft.UseCases.Contributors.Delete;

public record DeleteContributorCommand(ContributorId ContributorId) : ICommand<Result>;
