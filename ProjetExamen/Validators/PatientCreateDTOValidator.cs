namespace ProjetExamen.Validators
{
    using FluentValidation;
    using ProjetExamen.DTOs;

    public class PatientCreateDTOValidator : AbstractValidator<PatientCreateDTO>
    {
        public PatientCreateDTOValidator()
        {
            RuleFor(x => x.Nom).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Adresse).NotEmpty();
            RuleFor(x => x.Telephone)
                .Matches(@"^\+?\d{8,15}$").When(x => !string.IsNullOrEmpty(x.Telephone));
        }
    }
}
