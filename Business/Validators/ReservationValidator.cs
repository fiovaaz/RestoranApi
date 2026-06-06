using Business.DTOs;
using FluentValidation;

namespace Business.Validators;

public class CreateReservationDtoValidator : AbstractValidator<CreateReservationDto>
{
    public CreateReservationDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("Geçerli bir müşteri seçin.");

        RuleFor(x => x.TableId)
            .GreaterThan(0).WithMessage("Geçerli bir masa seçin.");

        RuleFor(x => x.ReservationDate)
            .GreaterThan(DateTime.Now).WithMessage("Rezervasyon tarihi gelecekte olmalıdır.");
    }
}
