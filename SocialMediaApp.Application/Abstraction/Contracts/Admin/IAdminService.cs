using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Admin;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Application.DTOs.Common;

namespace SocialMediaApp.Application.Abstraction.Contracts.Admin
{
    public interface IAdminService
    {
        Task<Result<Pagination<AdminUserSummaryDto>>> GetUsersAsync(PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> BanUserAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result> UnbanUserAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result<Pagination<AdminReportSummaryDto>>> GetReportsAsync(PagingSpecParams specParams, CancellationToken cancellationToken = default);
        Task<Result> ResolveReportAsync(int reportId, CancellationToken cancellationToken = default);
    }
}
