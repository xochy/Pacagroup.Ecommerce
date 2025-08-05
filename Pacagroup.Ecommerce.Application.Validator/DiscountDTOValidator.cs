using FluentValidation;
using Pacagroup.Ecommerce.Application.DTO;

namespace Pacagroup.Ecommerce.Application.Validator
{
    public class DiscountDTOValidator : AbstractValidator<DiscountDTO>
    {
        public DiscountDTOValidator() 
        {
            RuleFor(x => x.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage("Name is required.")
                .MaximumLength(100)
                .WithMessage("Name must not exceed 100 characters.");
            
            RuleFor(x => x.Description)
                .NotNull()
                .NotEmpty()
                .WithMessage("Description is required.")
                .MaximumLength(500)
                .WithMessage("Description must not exceed 500 characters.");
            
            RuleFor(x => x.Percent)
                .NotNull()
                .NotEmpty()
                .WithMessage("Discount percentage is required.")
                .InclusiveBetween(0, 100)
                .WithMessage("Discount percentage must be between 0 and 100.");
        }
    }
}
