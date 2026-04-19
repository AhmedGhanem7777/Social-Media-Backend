namespace SocialMediaApp.Application.DTOs.Admin
{
    public class AdminReportSummaryDto
    {
        public int Id { get; set; }
        public string ReporterId { get; set; } = null!;
        public string ReporterName { get; set; } = null!;
        public string ContentOwnerId { get; set; } = null!;
        public int ContentId { get; set; }
        public string ContentType { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public DateTime ReportedAt { get; set; }
        public bool IsResolved { get; set; }
    }
}
