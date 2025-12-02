using InsuranceAPI.Models;
using InsuranceAPI.Repositories;

namespace InsuranceAPI.Services
{

    // Services/PolicyService.cs
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepo;
        public PolicyService(IPolicyRepository policyRepo)
        {
            _policyRepo = policyRepo;
        }

        public async Task<IEnumerable<Policy>> GetPolicies(string userId) => await _policyRepo.GetPoliciesByUserAsync(userId);
        public async Task<Policy> GetPolicy(long id) => await _policyRepo.GetPolicyAsync(id);
        public async Task AddPolicy(Policy policy) => await _policyRepo.AddPolicyAsync(policy);
        public async Task UpdatePolicy(Policy policy) => await _policyRepo.UpdatePolicyAsync(policy);

        public async Task<IEnumerable<Policy>> GetExpiringPolicies(string userId)=>await _policyRepo.GetPoliciesExpiringSoon(userId);
        

    }

}
