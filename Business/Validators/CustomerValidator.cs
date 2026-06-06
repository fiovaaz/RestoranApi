using Business.DTOs;
using FluentValidation;

namespace Business.Validators;

public class CreateCustomerDtoValidator : AbstractValidator<CreateCustomerDto>
{
    public CreateCustomerDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Müşteri adı boş olamaz.")
            .MaximumLength(100).WithMessage("Müşteri adı 100 karakterden uzun olamaz.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Müşteri soyadı boş olamaz.")
            .MaximumLength(100).WithMessage("Müşteri soyadı 100 karakterden uzun olamaz.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon numarası boş olamaz.")
            .Matches(@"^\d{10,}$").WithMessage("Geçerli bir telefon numarası girin.");
    }
}

public class UpdateCustomerDtoValidator : AbstractValidator<UpdateCustomerDto>
{
    public UpdateCustomerDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Müşteri adı boş olamaz.")
            .MaximumLength(100).WithMessage("Müşteri adı 100 karakterden uzun olamaz.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Müşteri soyadı boş olamaz.")
            .MaximumLength(100).WithMessage("Müşteri soyadı 100 karakterden uzun olamaz.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon numarası boş olamaz.")
            .Matches(@"^\d{10,}$").WithMessage("Geçerli bir telefon numarası girin.");
    }
}
