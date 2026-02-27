using Claims.Contracts.Claims;
using Claims.Domain;

namespace Claims.Contracts.Mappings
{
    public static class ClaimMappings
    {
        public static Claim ToEntity(this CreateClaimRequest request)
        {
            return new Claim
            {
                CoverId = request.CoverId,
                Created = request.Created,
                Name = request.Name,
                Type = request.Type,
                DamageCost = request.DamageCost
            };
        }

        public static ClaimResponse ToResponse(this Claim entity)
        {
            return new ClaimResponse
            {
                Id = entity.Id,
                CoverId = entity.CoverId,
                Created = entity.Created,
                Name = entity.Name,
                Type = entity.Type,
                DamageCost = entity.DamageCost
            };
        }
    }
}