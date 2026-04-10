using FluentValidation;
using OrderFlow.API.Models;

namespace OrderFlow.API.Validators
{
    public class CatalogValidator : AbstractValidator<Catalog>
    {
        public CatalogValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Catalog name is required")
                .MaximumLength(100).WithMessage("Catalog name cannot exceed 100 characters");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("A valid CategoryId is required");
        }
    }
}
