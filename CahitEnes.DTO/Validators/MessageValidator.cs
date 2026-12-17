using CahitEnes.DTO.Concrete;
using FluentValidation;

namespace CahitEnes.DTO.Validators
{
    public class MessageValidator : AbstractValidator<MessageDto>
    {
        public MessageValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Ad boş olamaz")
                .MaximumLength(100).WithMessage("Ad en fazla 100 karakter olabilir");
            RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta boş olamaz")
                .EmailAddress().WithMessage("Geçerli bir e-posta yazın");
            RuleFor(x => x.Subject).NotEmpty().WithMessage("Konu boş olamaz")
                .MaximumLength(150).WithMessage("Konu en fazla 150 karakter olabilir");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Mesaj boş olamaz")
                .MaximumLength(1000).WithMessage("Mesaj en fazla 1000 karakter olabilir");
        }
    }
}
