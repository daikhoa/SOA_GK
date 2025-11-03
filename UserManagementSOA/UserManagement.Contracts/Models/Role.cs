namespace UserManagement.Contracts.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }

    // Role constants để tránh magic strings
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Manager = "Manager";
    }
}