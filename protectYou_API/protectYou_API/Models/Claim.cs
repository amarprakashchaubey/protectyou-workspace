using System.ComponentModel.DataAnnotations;

namespace protectYou_API.Models
{
    public class Claim
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string ClaimNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string PolicyNumber { get; set; } = string.Empty;
        public string ClaimType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime IncidentDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Submitted";
        public ICollection<ClaimStatusHistory> StatusHistory { get; set; }
            = new List<ClaimStatusHistory>();
        public ICollection<ClaimMessage> Messages { get; set; }
            = new List<ClaimMessage>();
        public ICollection<ClaimDocument> Documents { get; set; }
            = new List<ClaimDocument>();
    }
}
