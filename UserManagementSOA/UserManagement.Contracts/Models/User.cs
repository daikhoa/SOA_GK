using System.ComponentModel.DataAnnotations;

namespace UserManagement.Contracts.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property (sẽ được sử dụng trong Implementation)
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}