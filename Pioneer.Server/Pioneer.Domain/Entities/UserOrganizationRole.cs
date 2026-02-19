namespace Pioneer.Domain.Entities
{
    public class UserOrganizationRole : BaseEntity
    {
        public long Id { get; set; }

        public long UserId { get; set; }
        public int OrganizationId { get; set; }
        public int RoleId { get; set; }

        public User User { get; set; } = null!;
        public Organization Organization { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}
