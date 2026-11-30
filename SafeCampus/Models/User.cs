using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Role { get; set; } = "Student"; // Student, Faculty, Admin

        [StringLength(100)]
        public string? College { get; set; }

        [StringLength(50)]
        public string? Department { get; set; }

        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<IncidentReport> Reports { get; set; } = new List<IncidentReport>();
        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
        public ICollection<ForumComment> ForumComments { get; set; } = new List<ForumComment>();
    }
}
