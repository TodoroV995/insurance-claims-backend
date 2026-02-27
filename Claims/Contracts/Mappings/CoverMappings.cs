using Claims.Contracts.Covers;
using Claims.Domain;

namespace Claims.Contracts.Mappings
{
    public static class CoverMappings
    {
        public static Cover ToEntity(this CreateCoverRequest request)
        {
            return new Cover
            {
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Type = request.Type
            };
        }

        public static CoverResponse ToResponse(this Cover entity)
        {
            return new CoverResponse
            {
                Id = entity.Id,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Type = entity.Type,
                Premium = entity.Premium
            };
        }
    }
}