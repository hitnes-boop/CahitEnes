using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class ExperienceValidator : AbstractValidator<ExperienceDto>
    {
        public ExperienceValidator()
        {
            RuleFor(x => x.Company).NotEmpty().WithMessage("Kurum boş olamaz")
                .MaximumLength(150).WithMessage("Kurum en fazla 150 karakter olabilir");
            RuleFor(x => x.Position).NotEmpty().WithMessage("Görev boş olamaz")
                .MaximumLength(100).WithMessage("Görev en fazla 100 karakter olabilir");
            RuleFor(x => x.StartDate).Must(d => d.Year > 1950).WithMessage("Başlangıç tarihi seçin");
            RuleFor(x => x.EndDate).Must((dto, end) => end == null || end >= dto.StartDate)
                .WithMessage("Bitiş tarihi başlangıçtan önce olamaz");
        }
    }
}
