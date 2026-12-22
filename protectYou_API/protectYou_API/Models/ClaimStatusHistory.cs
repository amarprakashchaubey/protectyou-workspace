namespace protectYou_API.Models
{
    public class ClaimStatusHistory
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public Claim? Claim { get; set; }
    }
}
