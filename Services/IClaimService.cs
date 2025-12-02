// Services/IClaimService.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using InsuranceAPI.Models;


namespace InsuranceAPI.Services
{  
    public interface IClaimService
    {
        Task<IEnumerable<Claim>> GetClaims(string userId);
        Task<Claim> GetClaim(long id);
        Task AddClaim(Claim claim);
        Task UpdateClaim(Claim claim);
        Task DeleteClaim(long id);
    }

}
