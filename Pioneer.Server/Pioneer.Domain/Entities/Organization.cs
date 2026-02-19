namespace Pioneer.Domain.Entities
{
    public class Organization : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<UserOrganizationRole> Members { get; set; } = new List<UserOrganizationRole>();
    }
}
