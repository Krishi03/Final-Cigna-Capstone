// Repositories/PolicyRepository.cs
using Microsoft.EntityFrameworkCore;
using InsuranceAPI.Data;
using InsuranceAPI.Models;


namespace InsuranceAPI.Repositories
{


    public class PolicyRepository : IPolicyRepository
    {
        private readonly AppDbContext _context;
        public PolicyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByUserAsync(string userId)
        {
            return await _context.Policies.Where(p => p.UserId == userId).ToListAsync();
        }

        public async Task<Policy> GetPolicyAsync(long id)
        {
            return await _context.Policies.FindAsync(id);
        }

        public async Task AddPolicyAsync(Policy policy)
        {
            await _context.Policies.AddAsync(policy);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePolicyAsync(Policy policy)
        {
            _context.Policies.Update(policy);
            await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<Policy>> GetPoliciesExpiringSoon(string userId)
        {
            var today = DateTime.UtcNow;
            var cutoff = today.AddDays(30);
           
            return await _context.Policies
                .Where(p => p.UserId == userId && p.StartDate>=today && p.EndDate <= cutoff && p.Status == "Active")
                .ToListAsync();
        }

    }

}
