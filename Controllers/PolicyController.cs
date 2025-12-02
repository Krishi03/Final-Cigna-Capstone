using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InsuranceAPI.Services;
using InsuranceAPI.Models;

namespace InsuranceAPI.Controllers
{
    [ApiController]
    [Route("api/policies")]
    [Authorize]
    public class PolicyController : ControllerBase
    {
        private readonly IPolicyService _policyService;
        public PolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPolicies()
        {
            var userId = User.FindFirst("id").Value;
            var policies = await _policyService.GetPolicies(userId);
            return Ok(policies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPolicy(long id)
        {
            var policy = await _policyService.GetPolicy(id);
            if (policy == null) return NotFound();
            return Ok(policy);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePolicy([FromBody] Policy policy)
        {
            policy.UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("id")?.Value;
            await _policyService.AddPolicy(policy);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePolicy(long id, [FromBody] Policy policy)
        {
            policy.PolicyId = id;
            await _policyService.UpdatePolicy(policy);
            return Ok();
        }


        [HttpGet("expiring-soon")]
        public async Task<IActionResult> GetExpiringPolicies()
        {
            var userId = User.FindFirst("id").Value;
            var policies = await _policyService.GetExpiringPolicies(userId);
            return Ok(policies);
        }

    }

}
