using FluentValidation;
using ProjetExamen.DTOs;

namespace ProjetExamen.Validators
{
    public class MedicationTrackingCreateDTOValidator : AbstractValidator<MedicationTrackingCreateDTO>
    {
        public MedicationTrackingCreateDTOValidator()
        {
            RuleFor(x => x.PatientId)
                .GreaterThan(0)
                .WithMessage("Patient is required.");

            RuleFor(x => x.MedicationId)
                .GreaterThan(0)
                .WithMessage("Medication is required.");

            RuleFor(x => x.DateDebut)
                .NotEmpty()
                .WithMessage("Start date is required.")
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Start date cannot be in the future.");

            RuleFor(x => x.DateFin)
                .GreaterThanOrEqualTo(x => x.DateDebut)
                .When(x => x.DateFin.HasValue)
                .WithMessage("End date must be after or equal to start date.");

            RuleFor(x => x.Statut)
                .NotEmpty()
                .WithMessage("Status is required.")
                .MaximumLength(50)
                .WithMessage("Status cannot exceed 50 characters.")
                .Must(BeAValidStatus)
                .WithMessage("Invalid status. Valid statuses are: Active, Completed, Stopped, Pending");

            RuleFor(x => x.Remarques)
                .MaximumLength(500)
                .WithMessage("Notes cannot exceed 500 characters.");
        }

        private bool BeAValidStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
                return false;

            var validStatuses = new[] { "Active", "Completed", "Stopped", "Pending", "Active", "Completed", "Stopped", "Pending" };
            return validStatuses.Contains(status);
        }
    }

    public class MedicationTrackingUpdateDTOValidator : AbstractValidator<MedicationTrackingUpdateDTO>
    {
        public MedicationTrackingUpdateDTOValidator()
        {
            RuleFor(x => x.DateFin)
                .GreaterThan(DateTime.MinValue)
                .When(x => x.DateFin.HasValue)
                .WithMessage("Invalid end date.");

            RuleFor(x => x.Statut)
                .MaximumLength(50)
                .When(x => !string.IsNullOrEmpty(x.Statut))
                .WithMessage("Status cannot exceed 50 characters.")
                .Must(BeAValidStatus)
                .When(x => !string.IsNullOrEmpty(x.Statut))
                .WithMessage("Invalid status. Valid statuses are: Active, Completed, Stopped, Pending");

            RuleFor(x => x.Remarques)
                .MaximumLength(500)
                .When(x => !string.IsNullOrEmpty(x.Remarques))
                .WithMessage("Notes cannot exceed 500 characters.");
        }

        private bool BeAValidStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
                return true; // Allow null/empty for updates since it's optional

            var validStatuses = new[] { "Active", "Completed", "Stopped", "Pending" };
            return validStatuses.Contains(status);
        }
    }
}