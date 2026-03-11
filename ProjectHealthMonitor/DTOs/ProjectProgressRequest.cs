using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectHealthMonitor.DTOs
{
    public class ProjectProgressRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Project Name is required.")]
        public string? ProjectName { get; set; }

        [Required(ErrorMessage = "Site Engineer Name is required.")]
        public string? SiteEngineerName { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Total Floors Planned must be greater than zero.")]
        public int TotalFloorsPlanned { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Floors Completed must be a positive number.")]
        public int FloorsCompleted { get; set; }

        [Required]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Total Budget must be greater than zero.")]
        public decimal TotalBudget { get; set; }

        [Required]
        [Range(0, (double)decimal.MaxValue, ErrorMessage = "Amount Spent must be a positive number.")]
        public decimal AmountSpent { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FloorsCompleted > TotalFloorsPlanned)
            {
                yield return new ValidationResult(
                    "Floors Completed cannot exceed Total Floors Planned.",
                    new[] { nameof(FloorsCompleted) });
            }

            if (AmountSpent > TotalBudget)
            {
                yield return new ValidationResult(
                    "Amount Spent cannot exceed Total Budget.",
                    new[] { nameof(AmountSpent) });
            }
        }
    }
}
