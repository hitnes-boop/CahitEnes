using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class AboutValidator : AbstractValidator<AboutDto>
    {
        public AboutValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad soyad boş olamaz")
                .MaximumLength(100).WithMessage("Ad soyad en fazla 100 karakter olabilir");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Unvan boş olamaz")
                .MaximumLength(100).WithMessage("Unvan en fazla 100 karakter olabilir");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama boş olamaz")
                .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta boş olamaz")
                .EmailAddress().WithMessage("Geçerli bir e-posta yazın");
            RuleFor(x => x.GithubUrl).Must(u => string.IsNullOrEmpty(u) || u.StartsWith("https://"))
                .WithMessage("GitHub adresi https:// ile başlamalı");
        }
    }
}
