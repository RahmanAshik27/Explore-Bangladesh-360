
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExploreBangladesh360.BLL.DTOs;

public class UpdateGuideAvailabilityDTO : IValidatableObject
{
    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsAvailable { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartDate == default || EndDate == default)
        {
            yield return new ValidationResult(
                "Both start date and end date are required.",
                new[] { nameof(StartDate), nameof(EndDate) });
        }
        else if (EndDate < StartDate)
        {
            yield return new ValidationResult(
                "End date cannot be earlier than start date.",
                new[] { nameof(EndDate) });
        }
    }
}
