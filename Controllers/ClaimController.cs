using InsuranceAPI.Models;
using InsuranceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/claims")]
    [Authorize]
    public class ClaimController : ControllerBase
    {
        private readonly IClaimService _claimService;
        //private readonly UserManager<ApplicationUser> _userManager;
        //  UserManager<ApplicationUser> userManager
        public ClaimController(IClaimService claimService)
        {
            _claimService = claimService;
            //_userManager = userManager;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetClaims()
        {
            // _userManager.GetUserId(User);
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found.");

            var claims = await _claimService.GetClaims(userId);
            return Ok(claims);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClaim(long id)
        {
            var claim = await _claimService.GetClaim(id);
            if (claim == null) return NotFound();
            return Ok(claim);
        }

        [HttpPost]
        public async Task<IActionResult> CreateClaim([FromBody] Claim claim)
        {
            await _claimService.AddClaim(claim);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClaim(long id, [FromBody] Claim claim)
        {
            claim.ClaimId = id;
            await _claimService.UpdateClaim(claim);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClaim(long id)
        {
            await _claimService.DeleteClaim(id);
            return Ok();
        }
    }

}
