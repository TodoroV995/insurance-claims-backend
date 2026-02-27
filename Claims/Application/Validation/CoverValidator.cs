using Claims.Application.Exceptions;
using Claims.Application.Interfaces;
using Claims.Domain;

namespace Claims.Application.Validation
{
    public sealed class CoverValidator : IValidator<Cover>
    {
        private const int MaxInsurancePeriodDays = 365;

        public Task ValidateAndThrowAsync(Cover cover)
        {
            var errors = new Dictionary<string, string[]>();

            var today = DateTime.UtcNow.Date;
            var start = cover.StartDate.Date;
            var end = cover.EndDate.Date;

            if (start < today)
                errors["StartDate"] = new[] { "StartDate cannot be in the past." };

            if (end < start)
                errors["EndDate"] = new[] { "EndDate must be on/after StartDate." };

            var totalDays = (end - start).TotalDays;
            if (totalDays > MaxInsurancePeriodDays)
                errors["Period"] = new[] { "Total insurance period cannot exceed 1 year." };

            if (errors.Count > 0)
                throw new ValidationException(errors);

            return Task.CompletedTask;
        }
    }
}