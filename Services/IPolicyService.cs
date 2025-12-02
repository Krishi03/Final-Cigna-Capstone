// Services/IPolicyService.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceAPI.Models;

namespace InsuranceAPI.Services
{
    public interface IPolicyService
    {
        Task<IEnumerable<Policy>> GetPolicies(string userId);
        Task<Policy> GetPolicy(long id);
        Task AddPolicy(Policy policy);
        Task UpdatePolicy(Policy policy);

        Task<IEnumerable<Policy>> GetExpiringPolicies(string userId);
    }

}
