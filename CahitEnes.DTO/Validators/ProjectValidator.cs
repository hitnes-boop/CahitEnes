using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class ProjectValidator : AbstractValidator<ProjectDto>
    {
        public ProjectValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Proje adı boş olamaz")
                .MaximumLength(100).WithMessage("Proje adı en fazla 100 karakter olabilir");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz")
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Kategori seçin");
            RuleFor(x => x.GithubUrl).Must(u => string.IsNullOrEmpty(u) || u.StartsWith("https://"))
                .WithMessage("GitHub adresi https:// ile başlamalı");
            RuleFor(x => x.ImageUrl).Must(u => string.IsNullOrEmpty(u) || u.StartsWith("https://") || u.StartsWith("Content/"))
                .WithMessage("Görsel adresi https:// ya da Content/ ile başlamalı");
        }
    }
}
