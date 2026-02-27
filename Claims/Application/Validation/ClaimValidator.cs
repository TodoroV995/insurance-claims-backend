using Claims.Application.Exceptions;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Validation
{
    public sealed class ClaimValidator : IValidator<Claim>
    {
        private const decimal MaxDamageCost = 100_000m;

        private readonly ICoversRepository _coversRepo;

        public ClaimValidator(ICoversRepository coversRepo)
        {
            _coversRepo = coversRepo;
        }

        public async Task ValidateAndThrowAsync(Claim claim)
        {
            var errors = new Dictionary<string, string[]>();

            if (claim.DamageCost > MaxDamageCost)
                errors["DamageCost"] = new[] { $"DamageCost cannot exceed {MaxDamageCost:N0}." };

            var cover = await _coversRepo.GetByIdAsync(claim.CoverId);
            if (cover == null)
            {
                errors["CoverId"] = new[] { "CoverId must exist." };
            }
            else
            {
                var created = claim.Created.Date;
                if (created < cover.StartDate.Date || created > cover.EndDate.Date)
                    errors["Created"] = new[] { "Created date must be within the period of the related Cover." };
            }

            if (errors.Count > 0)
                throw new ValidationException(errors);
        }
    }
}