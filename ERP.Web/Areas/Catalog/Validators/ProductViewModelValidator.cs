using ERP.Language;
using ERP.Web.Areas.Catalog.Models;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ERP.Web.Areas.Catalog.Validators
{
    public class ProductViewModelValidator : AbstractValidator<ProductViewModel>
    {
        public ProductViewModelValidator(IStringLocalizer<SharedResource> localizer)
        {

            RuleFor(p => p.Barcode)
                .NotEmpty().WithMessage(localizer["Property is required."])
                .NotNull()
                .MaximumLength(50).WithMessage(localizer["Property must not exceed 50 characters."]);

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage(localizer["Property is required."])
                .NotNull()
                .MaximumLength(50).WithMessage(localizer["Property must not exceed 50 characters."]);

            RuleFor(p => p.Rate)
                .NotEmpty().WithMessage(localizer["Property is required."])
                .NotNull()
                .GreaterThanOrEqualTo(1).WithMessage(localizer["Property must be greater than 0"]);
        }
    }
}