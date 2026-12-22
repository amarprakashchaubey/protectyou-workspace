using protectYou_API.Models;

namespace protectYou_API.Interfaces
{
    public interface IClaimRepository
    {
        Task<List<Claim>> GetClaimsAsync(
            string? search,
            string? status,
            string? type);

        Task<Claim?> GetClaimByIdAsync(int id);

        Task<Claim?> GetClaimForUpdateAsync(int id);

        Task<bool> ClaimExistsAsync(int id);

        Task<List<ClaimStatusHistory>> GetClaimHistoryAsync(int id);

        Task AddClaimMessageAsync(ClaimMessage message);

        Task AddClaimDocumentAsync(ClaimDocument document);

        Task UpdateClaimStatusAsync(
            Claim claim,
            ClaimStatusHistory history);
    }
}