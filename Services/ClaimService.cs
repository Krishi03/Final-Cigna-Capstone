using InsuranceAPI.Repositories;
using InsuranceAPI.Models;

namespace InsuranceAPI.Services
{
    // Services/ClaimService.cs
    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _claimRepo;
        public ClaimService(IClaimRepository claimRepo)
        {
            _claimRepo = claimRepo;
        }

        public async Task<IEnumerable<Claim>> GetClaims(string userId) => await _claimRepo.GetClaimsByUserAsync(userId);

        public async Task<Claim> GetClaim(long id) => await _claimRepo.GetClaimAsync(id);

        public async Task AddClaim(Claim claim) => await _claimRepo.AddClaimAsync(claim);

        public async Task UpdateClaim(Claim claim) => await _claimRepo.UpdateClaimAsync(claim);

        public async Task DeleteClaim(long id)
        {
            var claim = await _claimRepo.GetClaimAsync(id);
            if (claim != null) await _claimRepo.DeleteClaimAsync(claim);
        }
    }

}
