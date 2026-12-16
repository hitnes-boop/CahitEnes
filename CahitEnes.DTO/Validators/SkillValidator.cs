using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class SkillValidator : AbstractValidator<SkillDto>
    {
        public SkillValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Yetenek adı boş olamaz")
                .MaximumLength(50).WithMessage("Yetenek adı en fazla 50 karakter olabilir");
            RuleFor(x => x.Level).InclusiveBetween(0, 100).WithMessage("Seviye 0 ile 100 arasında olmalı");
        }
    }
}
