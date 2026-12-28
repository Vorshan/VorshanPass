using MediatR;

namespace VorshanPass.Application.Queries.Reports;

public record GenerateReportQuery(Guid UserId, int ExpiringDaysWarning) : IRequest<byte[]>;
