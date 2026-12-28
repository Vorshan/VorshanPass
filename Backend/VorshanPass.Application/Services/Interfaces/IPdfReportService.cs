using VorshanPass.Application.DTOs;

namespace VorshanPass.Application.Services.Interfaces;

public interface IPdfReportService
{
    Task<byte[]> GenerateReportPdfAsync(ReportDataDto report);
}
