using Business.DTOs;
using FluentValidation;

namespace Business.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("Geçerli bir müşteri seçin.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Sipariş en az bir ürün içermelidir.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateOrderItemDtoValidator());
    }
}

public class CreateOrderItemDtoValidator : AbstractValidator<CreateOrderItemDto>
{
    public CreateOrderItemDtoValidator()
    {
        RuleFor(x => x.MenuItemId)
            .GreaterThan(0).WithMessage("Geçerli bir ürün seçin.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Adet 0'dan büyük olmalıdır.");
    }
}
