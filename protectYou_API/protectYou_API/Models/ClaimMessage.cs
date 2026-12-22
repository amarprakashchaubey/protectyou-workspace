namespace protectYou_API.Models
{
    public class ClaimMessage
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string Sender { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Claim? Claim { get; set; }
    }
}
