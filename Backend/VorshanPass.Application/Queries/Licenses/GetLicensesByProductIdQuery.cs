using MediatR;
using VorshanPass.Domain.Entities;

namespace VorshanPass.Application.Queries.Licenses;

public record GetLicensesByProductIdQuery(Guid UserId, Guid ProductId) : IRequest<IEnumerable<License>>;
public record GetLicenseActivationsQuery(Guid UserId, Guid LicenseId) : IRequest<IEnumerable<Activation>>;
