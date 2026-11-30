using System.ComponentModel.DataAnnotations;

namespace SafeCampus.Models
{
    public class EmergencyContact
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = "General";
        // General, Police, Medical, Campus Security, NGO, Counseling

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; } = 0;
    }

    public class SafetyTip
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = "General";

        [StringLength(50)]
        public string Icon { get; set; } = "shield";

        public bool IsActive { get; set; } = true;
    }
}
