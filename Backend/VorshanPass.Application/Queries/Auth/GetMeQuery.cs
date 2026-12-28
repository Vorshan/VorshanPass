using MediatR;
using VorshanPass.Application.DTOs;
using VorshanPass.Domain.Entities;

namespace VorshanPass.Application.Queries.Auth;

public record GetMeQuery(Guid UserId) : IRequest<User>;
