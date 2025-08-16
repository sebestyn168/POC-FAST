using FAST.POC.Models;
using FluentValidation;

namespace FAST.POC.Views.Validations;

public class PersonValidator : AbstractValidator<Person>
{
    public PersonValidator()
    {
        RuleFor(m => m.Firstname).Equal("Nicolas").WithMessage("Le prénom ne peut pas être différent de Nicolas");
        RuleFor(m => m.PhoneNumber).NotEmpty().WithMessage("Le numéro de téléphone est obligatoire");
        RuleFor(m => m.BirthDate).NotNull().WithMessage("La date de naissance est obligatoire");
        RuleFor(m => m.BirthDate).GreaterThan(new DateTime(1978, 1, 1)).WithMessage("La date de naissance doit être supérieure au 1er janvier 1978");
    }
}
