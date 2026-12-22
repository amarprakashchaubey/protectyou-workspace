using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProtectYou.API.Data;
using protectYou_API.Models;
using protectYou_API.DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace protectYou_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public ClaimsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetClaims(
                    [FromQuery] string? search,
                    [FromQuery] string? status,
                    [FromQuery] string? type)
        {
            var query = _context.Claims.AsNoTracking().AsQueryable();

            // Search by claim number, customer name or policy number
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.ClaimNumber.Contains(search) ||
                    c.CustomerName.Contains(search) ||
                    c.PolicyNumber.Contains(search));
            }

            // Filter by claim status
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            // Filter by claim type
            if (!string.IsNullOrWhiteSpace(type))
            {
                query = query.Where(c => c.ClaimType == type);
            }

            var claims = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(claims);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetClaimById(int id)
        {
            var claim = await _context.Claims
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.ClaimNumber,
                    c.CustomerName,
                    c.CustomerEmail,
                    c.PolicyNumber,
                    c.ClaimType,
                    c.Description,
                    c.IncidentDate,
                    c.CreatedAt,
                    c.Status,

                    StatusHistory = c.StatusHistory
                        .Select(h => new
                        {
                            h.Id,
                            h.OldStatus,
                            h.NewStatus,
                            h.ChangedAt
                        }).ToList(),

                    Messages = c.Messages
                        .Select(m => new
                        {
                            m.Id,
                            m.ClaimId,
                            m.Sender,
                            m.Message,
                            m.CreatedAt
                        }).ToList(),

                    Documents = c.Documents
                        .Select(d => new
                        {
                            d.Id,
                            d.ClaimId,
                            d.FileName,
                            d.FilePath,
                            d.UploadedAt
                        }).ToList()
                })
                .FirstOrDefaultAsync();

            if (claim == null)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            return Ok(claim);
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateClaimStatus(int id, [FromBody] UpdateClaimStatusRequest request)
        {
            var claim = await _context.Claims.FindAsync(id);

            if (claim == null)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            if (string.IsNullOrWhiteSpace(request.NewStatus))
            {
                return BadRequest(new { message = "New status is required." });
            }

            var oldStatus = claim.Status;

            if (oldStatus == request.NewStatus)
            {
                return BadRequest(new { message = "Claim already has this status." });
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            claim.Status = request.NewStatus;

            var history = new ClaimStatusHistory
            {
                ClaimId = claim.Id,
                OldStatus = oldStatus,
                NewStatus = request.NewStatus,
                ChangedAt = DateTime.UtcNow
            };

            _context.ClaimStatusHistories.Add(history);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Claim status updated successfully.",
                claimId = claim.Id,
                oldStatus,
                newStatus = claim.Status
            });
        }

        [HttpGet("{id:int}/history")]
        public async Task<IActionResult> GetClaimHistory(int id)
        {
            var claimExists = await _context.Claims
                .AnyAsync(c => c.Id == id);

            if (!claimExists)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            var history = await _context.ClaimStatusHistories
                .AsNoTracking()
                .Where(h => h.ClaimId == id)
                .OrderByDescending(h => h.ChangedAt)
                .Select(h => new
                {
                    h.Id,
                    h.OldStatus,
                    h.NewStatus,
                    h.ChangedAt
                })
                .ToListAsync();

            return Ok(history);
        }
        [HttpPost("{id:int}/messages")]
        public async Task<IActionResult> AddClaimMessage(
    int id,
    [FromBody] CreateClaimMessageRequest request)
        {
            var claimExists = await _context.Claims
                .AnyAsync(c => c.Id == id);

            if (!claimExists)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Sender) ||
                string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new
                {
                    message = "Sender and message are required."
                });
            }

            var claimMessage = new ClaimMessage
            {
                ClaimId = id,
                Sender = request.Sender,
                Message = request.Message,
                CreatedAt = DateTime.UtcNow
            };

            _context.ClaimMessages.Add(claimMessage);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetClaimById),
                new { id },
                claimMessage);
        }
        [HttpPost("{id:int}/documents")]
        public async Task<IActionResult> UploadDocument(
    int id,
    IFormFile file)
        {
            var claimExists = await _context.Claims
                .AnyAsync(c => c.Id == id);

            if (!claimExists)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "Please select a file." });
            }

            // Basic file size validation: 10 MB
            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest(new { message = "Maximum file size is 10 MB." });
            }

            var uploadsFolder = Path.Combine(
                _environment.ContentRootPath,
                "uploads",
                id.ToString());

            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(file.FileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(uploadsFolder, storedFileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new ClaimDocument
            {
                ClaimId = id,
                FileName = Path.GetFileName(file.FileName),
                FilePath = Path.Combine("uploads", id.ToString(), storedFileName),
                UploadedAt = DateTime.UtcNow
            };

            _context.ClaimDocuments.Add(document);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Document uploaded successfully.",
                document.Id,
                document.FileName,
                document.UploadedAt
            });
        }
    }
}
