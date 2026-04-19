using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Abstraction.Contracts.Report;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Report;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities._Common.Enums;
using SocialMediaApp.Core.Entities.Posts;
using SocialMediaApp.Core.Entities.Reels;
using SocialMediaApp.Core.Entities.Reports;
using SocialMediaApp.Core.Entities.Stories;
using SocialMediaApp.Core.Specifications.Reports;
using System.Security.Claims;

namespace SocialMediaApp.Application.Services.Reports
{
    public class ReportService(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _localizer) : IReportService
    {
        // Submits a new report for a specific piece of content after validating its existence.
        public async Task<Result> ReportAsync(ClaimsPrincipal claimsPrincipal, ReportToCreateDto dto, CancellationToken cancellationToken = default)
        {
            // Verify authorized user
            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Result.Failure(Error.Unauthorized);

            // Verify existence of target content across different types
            bool exists = dto.ContentType switch
            {
                ContentType.Post => await _unitOfWork.GetRepository<Post, int>().AnyAsync(p => p.Id == dto.ContentId, cancellationToken),
                ContentType.Reel => await _unitOfWork.GetRepository<Reel, int>().AnyAsync(r => r.Id == dto.ContentId, cancellationToken),
                ContentType.Story => await _unitOfWork.GetRepository<Story, int>().AnyAsync(s => s.Id == dto.ContentId, cancellationToken),
                _ => false
            };

            if (!exists) return Result.Failure(Error.NotFound(_localizer["Report.ContentNotFound"]));

            // Prevent duplicate reports from the same user on the same item
            var spec = new ReportByUserSpecification(userId, dto.ContentId, dto.ContentType);
            var existingReport = await _unitOfWork.GetRepository<Report, int>().GetByIdWithSpecAsync(spec, cancellationToken);
            if (existingReport != null) return Result.Failure(Error.Conflict(_localizer["Report.AlreadyReported"]));

            // Persist report data with specific content mapping
            var report = new Report
            {
                UserId = userId,
                ContentId = dto.ContentId,
                ContentType = dto.ContentType,
                PostId = dto.ContentType == ContentType.Post ? dto.ContentId : null,
                ReelId = dto.ContentType == ContentType.Reel ? dto.ContentId : null,
                Reason = dto.Reason
            };

            await _unitOfWork.GetRepository<Report, int>().AddAsync(report, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            return result > 0 ? Result.Success() : Result.Failure(Error.InternalServerError);
        }
    }
}
