namespace Pioneer.Domain.Entities
{
    public class User : BaseEntity
    {
        public long Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsEmailVerified { get; set; }

        // Navigation
        public UserDetail Detail { get; set; } = null!;
        public ICollection<UserLoginProvider> LoginProviders { get; set; }
            = new List<UserLoginProvider>();

        public ICollection<UserOrganizationRole> OrganizationRoles { get; set; }
            = new List<UserOrganizationRole>();
    }
}
