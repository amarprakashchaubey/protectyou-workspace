using Microsoft.AspNetCore.Mvc;
using protectYou_API.Interfaces;
using protectYou_API.Models;
using protectYou_API.DTO;

namespace protectYou_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IClaimService _claimService;
        private readonly IWebHostEnvironment _environment;
        public ClaimsController(IClaimService claimService, IWebHostEnvironment environment)
        {
            _claimService = claimService;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetClaims([FromQuery] string? search, [FromQuery] string? status, [FromQuery] string? type)
        {
            var claims = await _claimService.GetClaimsAsync(
                search, status, type);

            return Ok(claims);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetClaimById(int id)
        {
            var claim = await _claimService.GetClaimByIdAsync(id);

            if (claim == null)
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            var result = new
            {
                claim.Id,
                claim.ClaimNumber,
                claim.CustomerName,
                claim.CustomerEmail,
                claim.PolicyNumber,
                claim.ClaimType,
                claim.Description,
                claim.IncidentDate,
                claim.CreatedAt,
                claim.Status,

                StatusHistory = claim.StatusHistory.Select(h => new
                {
                    h.Id,
                    h.OldStatus,
                    h.NewStatus,
                    h.ChangedAt
                }),

                Messages = claim.Messages.Select(m => new
                {
                    m.Id,
                    m.ClaimId,
                    m.Sender,
                    m.Message,
                    m.CreatedAt
                }),

                Documents = claim.Documents.Select(d => new
                {
                    d.Id,
                    d.ClaimId,
                    d.FileName,
                    d.FilePath,
                    d.UploadedAt
                })
            };

            return Ok(result);
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateClaimStatus(int id, [FromBody] UpdateClaimStatusRequest request)
        {
            try
            {
                var history = await _claimService.UpdateClaimStatusAsync(
                    id, request.NewStatus);

                if (history == null)
                {
                    return NotFound(new
                    {
                        message = $"Claim with ID {id} was not found."
                    });
                }

                return Ok(new
                {
                    message = "Claim status updated successfully.",
                    claimId = history.ClaimId,
                    oldStatus = history.OldStatus,
                    newStatus = history.NewStatus
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}/history")]
        public async Task<IActionResult> GetClaimHistory(int id)
        {
            if (!await _claimService.ClaimExistsAsync(id))
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            var history = await _claimService.GetClaimHistoryAsync(id);

            var result = history.Select(h => new
            {
                h.Id,
                h.OldStatus,
                h.NewStatus,
                h.ChangedAt
            });

            return Ok(result);
        }

        [HttpPost("{id:int}/messages")]
        public async Task<IActionResult> AddClaimMessage(
            int id,
            [FromBody] CreateClaimMessageRequest request)
        {
            try
            {
                var message = await _claimService.AddClaimMessageAsync(
                    id,
                    request.Sender,
                    request.Message);

                if (message == null)
                {
                    return NotFound(new
                    {
                        message = $"Claim with ID {id} was not found."
                    });
                }

                return CreatedAtAction(
                    nameof(GetClaimById),
                    new { id },
                    message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/claims/1/documents
        [HttpPost("{id:int}/documents")]
        public async Task<IActionResult> UploadDocument(
            int id,
            IFormFile file)
        {
            if (!await _claimService.ClaimExistsAsync(id))
            {
                return NotFound(new
                {
                    message = $"Claim with ID {id} was not found."
                });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Please select a file."
                });
            }

            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest(new
                {
                    message = "Maximum file size is 10 MB."
                });
            }

            var uploadsFolder = Path.Combine(
                _environment.ContentRootPath,
                "uploads",
                id.ToString());

            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(file.FileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadsFolder,
                storedFileName);

            try
            {
                await using (var stream = new FileStream(
                    filePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                var document = new ClaimDocument
                {
                    ClaimId = id,
                    FileName = Path.GetFileName(file.FileName),
                    FilePath = Path.Combine(
                        "uploads",
                        id.ToString(),
                        storedFileName),
                    UploadedAt = DateTime.UtcNow
                };

                await _claimService.AddClaimDocumentAsync(document);

                return Ok(new
                {
                    message = "Document uploaded successfully.",
                    document.Id,
                    document.FileName,
                    document.UploadedAt
                });
            }
            catch
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                throw;
            }
        }
    }
}