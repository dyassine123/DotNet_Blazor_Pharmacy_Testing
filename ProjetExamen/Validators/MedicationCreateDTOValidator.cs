namespace ProjetExamen.Validators
{
    using FluentValidation;
    using ProjetExamen.DTOs;

    public class MedicationCreateDTOValidator : AbstractValidator<MedicationCreateDTO>
    {
        public MedicationCreateDTOValidator()
        {
            RuleFor(x => x.Nom).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Forme).NotEmpty();
            RuleFor(x => x.Dosage).NotEmpty();
            RuleFor(x => x.Stock).NotEmpty().GreaterThanOrEqualTo(0);
        }
    }
}
