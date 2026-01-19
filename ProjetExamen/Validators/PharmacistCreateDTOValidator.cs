using FluentValidation;
using ProjetExamen.DTOs;

namespace ProjetExamen.Validators
{
    public class PharmacistCreateDTOValidator : AbstractValidator<PharmacistCreateDTO>
    {
        public PharmacistCreateDTOValidator()
        {
            RuleFor(x => x.Nom).NotEmpty();
            RuleFor(x => x.Prenom).NotEmpty();
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Telephone).NotEmpty();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        }
    }
}
