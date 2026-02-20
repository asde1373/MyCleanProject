using Maha.Soft.Core.ContributorAggregate;
using Vogen;

namespace Maha.Soft.Infrastructure.Data.Config;

[EfCoreConverter<ContributorId>]
[EfCoreConverter<ContributorName>]
internal partial class VogenEfCoreConverters;
