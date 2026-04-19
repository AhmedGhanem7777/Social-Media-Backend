using SocialMediaApp.Core.Entities._Common.Enums;

namespace SocialMediaApp.Application.DTOs.Report
{
    public class ReportToCreateDto
    {
        public int ContentId { get; set; }
        public ContentType ContentType { get; set; }
        public required string Reason { get; set; }
    }
}
