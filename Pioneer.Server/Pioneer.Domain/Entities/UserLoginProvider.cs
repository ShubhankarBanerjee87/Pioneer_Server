namespace Pioneer.Domain.Entities
{
    public class UserLoginProvider : BaseEntity
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string Provider { get; set; } = null!; // "Google"
        public string ProviderKey { get; set; } = null!; // Google sub ID

        public User User { get; set; } = null!;
    }
}
