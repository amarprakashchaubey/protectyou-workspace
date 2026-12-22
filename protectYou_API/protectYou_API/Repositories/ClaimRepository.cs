using Microsoft.EntityFrameworkCore;
using ProtectYou.API.Data;
using protectYou_API.Interfaces;
using protectYou_API.Models;

namespace protectYou_API.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly AppDbContext _context;

        public ClaimRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Claim>> GetClaimsAsync(
            string? search,
            string? status,
            string? type)
        {
            var query = _context.Claims
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.ClaimNumber.Contains(search) ||
                    c.CustomerName.Contains(search) ||
                    c.PolicyNumber.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(c => c.Status == status);

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(c => c.ClaimType == type);

            return await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Claim?> GetClaimByIdAsync(int id)
        {
            return await _context.Claims
                .AsNoTracking()
                .Include(c => c.StatusHistory)
                .Include(c => c.Messages)
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Claim?> GetClaimForUpdateAsync(int id)
        {
            return await _context.Claims
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ClaimExistsAsync(int id)
        {
            return await _context.Claims
                .AnyAsync(c => c.Id == id);
        }

        public async Task<List<ClaimStatusHistory>> GetClaimHistoryAsync(
            int id)
        {
            return await _context.ClaimStatusHistories
                .AsNoTracking()
                .Where(h => h.ClaimId == id)
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();
        }

        public async Task AddClaimMessageAsync(ClaimMessage message)
        {
            await _context.ClaimMessages.AddAsync(message);
            await _context.SaveChangesAsync();
        }

        public async Task AddClaimDocumentAsync(ClaimDocument document)
        {
            await _context.ClaimDocuments.AddAsync(document);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateClaimStatusAsync(
            Claim claim,
            ClaimStatusHistory history)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            claim.Status = history.NewStatus;

            await _context.ClaimStatusHistories.AddAsync(history);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
    }
}