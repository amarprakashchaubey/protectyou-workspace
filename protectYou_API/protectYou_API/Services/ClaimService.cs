using protectYou_API.Interfaces;
using protectYou_API.Models;

namespace protectYou_API.Services
{
    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _repository;

        public ClaimService(IClaimRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Claim>> GetClaimsAsync(
            string? search,
            string? status,
            string? type)
        {
            return await _repository.GetClaimsAsync(
                search, status, type);
        }

        public async Task<Claim?> GetClaimByIdAsync(int id)
        {
            return await _repository.GetClaimByIdAsync(id);
        }

        public async Task<bool> ClaimExistsAsync(int id)
        {
            return await _repository.ClaimExistsAsync(id);
        }

        public async Task<List<ClaimStatusHistory>> GetClaimHistoryAsync(
            int id)
        {
            return await _repository.GetClaimHistoryAsync(id);
        }

        public async Task<ClaimStatusHistory?> UpdateClaimStatusAsync(
            int id,
            string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("New status is required.");

            var claim = await _repository.GetClaimForUpdateAsync(id);

            if (claim == null)
                return null;

            if (claim.Status == newStatus)
                throw new InvalidOperationException(
                    "Claim already has this status.");

            var history = new ClaimStatusHistory
            {
                ClaimId = claim.Id,
                OldStatus = claim.Status,
                NewStatus = newStatus,
                ChangedAt = DateTime.UtcNow
            };

            await _repository.UpdateClaimStatusAsync(claim, history);

            return history;
        }

        public async Task<ClaimMessage?> AddClaimMessageAsync(
            int id,
            string sender,
            string message)
        {
            if (string.IsNullOrWhiteSpace(sender) ||
                string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException(
                    "Sender and message are required.");
            }

            if (!await _repository.ClaimExistsAsync(id))
                return null;

            var claimMessage = new ClaimMessage
            {
                ClaimId = id,
                Sender = sender,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddClaimMessageAsync(claimMessage);

            return claimMessage;
        }

        public async Task AddClaimDocumentAsync(ClaimDocument document)
        {
            await _repository.AddClaimDocumentAsync(document);
        }
    }
}