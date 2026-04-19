using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Report;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.Report
{
    public interface IReportService
    {
        Task<Result> ReportAsync(ClaimsPrincipal claimsPrincipal, ReportToCreateDto dto, CancellationToken cancellationToken = default);
    }
}
