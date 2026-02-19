namespace Pioneer.Domain.Entities
{
    public class UserDetail : BaseEntity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
        public User User { get; set; } = null!;
    }
}
