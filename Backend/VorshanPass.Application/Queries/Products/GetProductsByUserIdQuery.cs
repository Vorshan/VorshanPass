using MediatR;
using VorshanPass.Domain.Entities;

namespace VorshanPass.Application.Queries.Products;

public record GetProductsByUserIdQuery(Guid UserId) : IRequest<IEnumerable<Product>>;
