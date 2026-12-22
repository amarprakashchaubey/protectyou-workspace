using protectYou_API.Models;

namespace protectYou_API.Interfaces
{
    public interface IClaimService
    {
        Task<List<Claim>> GetClaimsAsync(
            string? search,
            string? status,
            string? type);

        Task<Claim?> GetClaimByIdAsync(int id);

        Task<ClaimStatusHistory?> UpdateClaimStatusAsync(
            int id,
            string newStatus);

        Task<List<ClaimStatusHistory>> GetClaimHistoryAsync(int id);

        Task<ClaimMessage?> AddClaimMessageAsync(
            int id,
            string sender,
            string message);

        Task<bool> ClaimExistsAsync(int id);

        Task AddClaimDocumentAsync(ClaimDocument document);
    }
}