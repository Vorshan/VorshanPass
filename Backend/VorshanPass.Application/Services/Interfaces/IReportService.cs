using VorshanPass.Application.DTOs;

namespace VorshanPass.Application.Services.Interfaces;

public interface IReportService
{
    Task<ReportDataDto> GenerateReportForUserAsync(Guid userId, int expiringDaysWarning);
}
