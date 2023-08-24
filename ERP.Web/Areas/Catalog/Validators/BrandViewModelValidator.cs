using ERP.Language;
using ERP.Web.Areas.Catalog.Models;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace ERP.Web.Areas.Catalog.Validators
{
    public class BrandViewModelValidator : AbstractValidator<BrandViewModel>
    {

        public BrandViewModelValidator(IStringLocalizer<SharedResource> localizer)
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage(localizer["Property is required."])
                .NotNull()
                .MaximumLength(50).WithMessage(localizer["Property must not exceed 50 characters."]);            
        }
    }
}