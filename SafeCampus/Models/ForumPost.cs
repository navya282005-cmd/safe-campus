using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models
{
    public class ForumPost
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = "General";
        // General, Safety Tips, Support, Awareness, Resources

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsAnonymous { get; set; } = false;
        public int Upvotes { get; set; } = 0;
        public bool IsApproved { get; set; } = true;

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<ForumComment> Comments { get; set; } = new List<ForumComment>();
    }

    public class ForumComment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsAnonymous { get; set; } = false;

        public int PostId { get; set; }
        public ForumPost? Post { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
