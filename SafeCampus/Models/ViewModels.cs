using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = "Student";

        [Required(ErrorMessage = "College/University name is required")]
        public string College { get; set; } = string.Empty;

        public string? Department { get; set; }
    }

    public class ReportIncidentViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, MinimumLength = 20, ErrorMessage = "Description must be at least 20 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Incident type is required")]
        public string IncidentType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Severity is required")]
        public string Severity { get; set; } = "Medium";

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; } = DateTime.Now;

        public bool IsAnonymous { get; set; } = false;
        public bool NotifyAuthorities { get; set; } = false;

        public string? WitnessName { get; set; }
        public string? WitnessContact { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalReports { get; set; }
        public int PendingReports { get; set; }
        public int ResolvedReports { get; set; }
        public int TotalUsers { get; set; }
        public int TotalPosts { get; set; }
        public List<IncidentReport> RecentReports { get; set; } = new();
        public List<ForumPost> RecentPosts { get; set; } = new();
        public Dictionary<string, int> ReportsByType { get; set; } = new();
        public Dictionary<string, int> ReportsBySeverity { get; set; } = new();
    }
}
