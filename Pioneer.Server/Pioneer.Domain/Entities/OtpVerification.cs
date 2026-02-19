namespace Pioneer.Domain.Entities
{
    public class OtpVerification : BaseEntity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string OtpCode { get; set; } = null!;
        public DateTime ExpiryAtUtc { get; set; }
        public bool IsUsed { get; set; }
        public User User { get; set; } = null!;
    }
}
