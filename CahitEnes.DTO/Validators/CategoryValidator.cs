using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class CategoryValidator : AbstractValidator<CategoryDto>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori adı boş olamaz")
                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir");
        }
    }
}
