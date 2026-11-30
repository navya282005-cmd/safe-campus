using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models
{
    public class IncidentReport
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string IncidentType { get; set; } = string.Empty;
        // Harassment, Stalking, Physical Assault, Verbal Abuse, Cyberbullying, Unsafe Location, Other

        [Required, StringLength(50)]
        public string Severity { get; set; } = "Medium";
        // Low, Medium, High, Critical

        [StringLength(300)]
        public string Location { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; } = DateTime.UtcNow;
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        public bool IsAnonymous { get; set; } = false;

        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        // Pending, Under Review, Resolved, Dismissed

        public string? AdminNotes { get; set; }

        // FK
        public int? UserId { get; set; }
        public User? User { get; set; }

        public string? WitnessName { get; set; }
        public string? WitnessContact { get; set; }

        public bool NotifyAuthorities { get; set; } = false;

        public ICollection<ReportUpdate> Updates { get; set; } = new List<ReportUpdate>();
    }

    public class ReportUpdate
    {
        public int Id { get; set; }
        public int ReportId { get; set; }
        public IncidentReport? Report { get; set; }
        public string UpdateText { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
