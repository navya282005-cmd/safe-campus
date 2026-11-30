using Microsoft.EntityFrameworkCore;
using SafeCampus.Models;

namespace SafeCampus.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<IncidentReport> IncidentReports { get; set; }
        public DbSet<ReportUpdate> ReportUpdates { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<ForumComment> ForumComments { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<SafetyTip> SafetyTips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed admin user
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                FullName = "Admin User",
                Email = "admin@safecampus.edu",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Phone = "9000000000",
                Role = "Admin",
                College = "SafeCampus University",
                Department = "Administration",
                IsVerified = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });

            // Seed emergency contacts
            modelBuilder.Entity<EmergencyContact>().HasData(
                new EmergencyContact { Id = 1, Name = "National Emergency", Phone = "112", Description = "All-purpose emergency helpline", Category = "Police", SortOrder = 1 },
                new EmergencyContact { Id = 2, Name = "Women Helpline", Phone = "1091", Description = "24/7 helpline for women in distress", Category = "NGO", SortOrder = 2 },
                new EmergencyContact { Id = 3, Name = "Police", Phone = "100", Description = "Local police emergency", Category = "Police", SortOrder = 3 },
                new EmergencyContact { Id = 4, Name = "Ambulance", Phone = "108", Description = "Medical emergency services", Category = "Medical", SortOrder = 4 },
                new EmergencyContact { Id = 5, Name = "Campus Security", Phone = "9876543210", Description = "24/7 campus security desk", Category = "Campus Security", SortOrder = 5 },
                new EmergencyContact { Id = 6, Name = "Cyber Crime Helpline", Phone = "1930", Description = "Report online harassment & cyber crimes", Category = "Police", SortOrder = 6 },
                new EmergencyContact { Id = 7, Name = "NIMHANS Counseling", Phone = "080-46110007", Description = "Mental health & trauma counseling", Category = "Counseling", SortOrder = 7 },
                new EmergencyContact { Id = 8, Name = "iCall Helpline", Phone = "9152987821", Description = "Free counseling by TISS-trained professionals", Category = "Counseling", SortOrder = 8 }
            );

            // Seed safety tips
            modelBuilder.Entity<SafetyTip>().HasData(
                new SafetyTip { Id = 1, Title = "Stay Alert in Isolated Areas", Content = "Avoid walking alone in poorly lit or isolated areas especially after dark. Stick to well-lit, populated paths.", Category = "Personal Safety", Icon = "eye" },
                new SafetyTip { Id = 2, Title = "Share Your Location", Content = "Always share your live location with a trusted friend or family member when traveling alone or staying late on campus.", Category = "Digital Safety", Icon = "map-pin" },
                new SafetyTip { Id = 3, Title = "Trust Your Instincts", Content = "If something feels wrong, it probably is. Remove yourself from uncomfortable situations immediately without hesitation.", Category = "Personal Safety", Icon = "heart" },
                new SafetyTip { Id = 4, Title = "Know Your Emergency Contacts", Content = "Save campus security, women's helpline (1091), and police (100) on speed dial. Quick access can save lives.", Category = "Emergency", Icon = "phone" },
                new SafetyTip { Id = 5, Title = "Report Incidents Promptly", Content = "Report any harassment or unsafe situation immediately — even anonymously. Early reporting prevents escalation.", Category = "Reporting", Icon = "flag" },
                new SafetyTip { Id = 6, Title = "Digital Safety Matters", Content = "Be careful about sharing personal information online. Enable privacy settings on all social media platforms.", Category = "Digital Safety", Icon = "lock" }
            );
        }
    }
}
