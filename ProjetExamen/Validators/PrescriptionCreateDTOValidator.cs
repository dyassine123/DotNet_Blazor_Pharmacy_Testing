namespace ProjetExamen.Validators
{
    using FluentValidation;
    using ProjetExamen.DTOs;

    public class PrescriptionCreateDTOValidator : AbstractValidator<PrescriptionCreateDTO>
    {
        public PrescriptionCreateDTOValidator()
        {
            RuleFor(x => x.PatientId).GreaterThan(0);
            //RuleFor(x => x.PharmacistId).GreaterThan(0);

            RuleFor(x => x.DateExpiration)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("La date d'expiration doit être future.");

            RuleForEach(x => x.Details)
                .SetValidator(new PrescriptionDetailCreateDTOValidator());
        }
    }

    public class PrescriptionDetailCreateDTOValidator : AbstractValidator<PrescriptionDetailCreateDTO>
    {
        public PrescriptionDetailCreateDTOValidator()
        {
            RuleFor(x => x.MedicationId).GreaterThan(0);
            RuleFor(x => x.Quantite).GreaterThan(0);
            RuleFor(x => x.Duree).GreaterThan(0);
            RuleFor(x => x.Frequence).GreaterThan(0);
            RuleFor(x => x.Posologie).NotEmpty();
        }
    }

}
