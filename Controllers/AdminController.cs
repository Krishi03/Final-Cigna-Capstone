using InsuranceAPI.Data;
using InsuranceAPI.DTOs.Admin;
using InsuranceAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---------------- USERS ----------------
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userManager.Users
                .Select(u => new { u.Id, u.UserName, u.FullName })
                .ToListAsync();
            return Ok(users);
        }

        // ---------------- POLICIES ----------------
        [HttpGet("users/{userId}/policies")]
        public async Task<IActionResult> GetPoliciesForUser(string userId)
        {
            var policies = await _context.Policies.Where(p => p.UserId == userId).ToListAsync();
            return Ok(policies);
        }

        [HttpPut("policies/{id}")]
        public async Task<IActionResult> UpdatePolicy(long id, PolicyUpdateDto dto)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null) return NotFound();

            policy.Insurer = dto.Insurer;
            policy.PolicyType = dto.PolicyType;
            policy.PremiumAmt = dto.PremiumAmt;
            policy.StartDate = dto.StartDate;
            policy.EndDate = dto.EndDate;
            policy.Status = dto.Status;

            _context.Policies.Update(policy);
            await _context.SaveChangesAsync();

            return Ok(policy);
        }

        [HttpDelete("policies/{id}")]
        public async Task<IActionResult> DeletePolicy(long id)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null) return NotFound();

            _context.Policies.Remove(policy);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ---------------- CLAIMS ----------------
        [HttpGet("users/{userId}/claims")]
        public async Task<IActionResult> GetClaimsForUser(string userId)
        {
            var claims = await _context.Claims.Where(c => c.UserId == userId).ToListAsync();
            return Ok(claims);
        }

        [HttpPut("claims/{id}")]
        public async Task<IActionResult> UpdateClaimStatus(long id, ClaimStatusUpdateDto dto)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound();

            claim.Status = dto.Status;
            _context.Claims.Update(claim);
            await _context.SaveChangesAsync();

            return Ok(claim);
        }

        [HttpDelete("claims/{id}")]
        public async Task<IActionResult> DeleteClaim(long id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null) return NotFound(new { message = "Claim not found" });

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}