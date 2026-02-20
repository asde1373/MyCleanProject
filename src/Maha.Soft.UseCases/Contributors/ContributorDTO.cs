using Maha.Soft.Core.ContributorAggregate;

namespace Maha.Soft.UseCases.Contributors;
public record ContributorDto(ContributorId Id, ContributorName Name, PhoneNumber PhoneNumber);
