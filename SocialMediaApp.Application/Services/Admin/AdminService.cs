using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Application.Abstraction.Contracts.Admin;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Admin;
using SocialMediaApp.Application.DTOs.Common;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Entities.Reports;
using SocialMediaApp.Core.Specifications._Common.Feed;
using SocialMediaApp.Core.Specifications.Reports;

using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Resources;

namespace SocialMediaApp.Application.Services.Admin
{
    public class AdminService(UserManager<ApplicationUser> _userManager, IUnitOfWork _unitOfWork, IMapper _mapper, IStringLocalizer<SharedResource> _localizer) : IAdminService
    {
        // Retrieves a paginated list of users for administration purposes.
        public async Task<Result<Pagination<AdminUserSummaryDto>>> GetUsersAsync(PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var query = _userManager.Users;
            var totalCount = await query.CountAsync(cancellationToken);
            
            // Apply pagination and ordering
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((specParams.PageIndex - 1) * specParams.PageSize)
                .Take(specParams.PageSize)
                .ToListAsync(cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<AdminUserSummaryDto>>(users);
            return Result.Success(new Pagination<AdminUserSummaryDto>(specParams.PageIndex, specParams.PageSize, totalCount, dtos));
        }

        // Bans a user by setting their IsActive status to false.
        public async Task<Result> BanUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

            // Deactivate user account
            user.IsActive = false;
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded ? Result.Success(_localizer["Admin.UserBanned"]) : Result.Failure(Error.InternalServerError);
        }

        // Unbans a user by setting their IsActive status to true.
        public async Task<Result> UnbanUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return Result.Failure(Error.NotFound(_localizer["User.NotFound"]));

            // Reactivate user account
            user.IsActive = true;
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded ? Result.Success(_localizer["Admin.UserUnbanned"]) : Result.Failure(Error.InternalServerError);
        }

        // Retrieves a paginated list of user reports.
        public async Task<Result<Pagination<AdminReportSummaryDto>>> GetReportsAsync(PagingSpecParams specParams, CancellationToken cancellationToken = default)
        {
            var spec = new ReportSpecification(specParams.PageIndex, specParams.PageSize);
            var reports = await _unitOfWork.GetRepository<Report, int>().GetAllWithSpecAsync(spec, cancellationToken: cancellationToken);
            
            // Get total count of reports
            var totalCount = await _unitOfWork.GetRepository<Report, int>().CountAsync(new ReportCountSpecification(), cancellationToken);

            var dtos = _mapper.Map<IReadOnlyList<AdminReportSummaryDto>>(reports);
            return Result.Success(new Pagination<AdminReportSummaryDto>(specParams.PageIndex, specParams.PageSize, totalCount, dtos));
        }

        // Resolves a report by marking it as resolved in the database.
        public async Task<Result> ResolveReportAsync(int reportId, CancellationToken cancellationToken = default)
        {
            var report = await _unitOfWork.GetRepository<Report, int>().GetByIdAsync(reportId, cancellationToken);
            if (report is null) return Result.Failure(Error.NotFound(_localizer["Admin.ReportNotFound"]));

            // Mark report as resolved
            report.IsResolved = true;
            _unitOfWork.GetRepository<Report, int>().Update(report);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            return result > 0 ? Result.Success(_localizer["Admin.ReportResolved"]) : Result.Failure(Error.InternalServerError);
        }
    }
}
