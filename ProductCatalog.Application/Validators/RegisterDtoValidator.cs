using FluentValidation;
using ProductCatalog.Application.Dtos.Auth;
using System.Text.RegularExpressions;

namespace ProductCatalog.Application.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email boş olamaz.")
                .Must(IsValidEmail).WithMessage("Email '@' içermeli ve gmail.com, hotmail.com, icloud.com, outlook.com ile bitmelidir.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş olamaz.")
                .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
                .Must(HasStrongPattern).WithMessage("Zayıf şifre: büyük harf, küçük harf, rakam ve sembol içermelidir.");
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return false;

            var allowedDomains = new[] { "gmail.com", "hotmail.com", "icloud.com", "outlook.com" };
            var domain = email.Split('@').Last().ToLower();
            return allowedDomains.Contains(domain);
        }

        private bool HasStrongPattern(string password)
        {
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(ch => "!@#$%^&*()-_=+{}[]|:;'<>,.?/`~".Contains(ch));

            int score = Convert.ToInt32(hasUpper) + Convert.ToInt32(hasLower) + Convert.ToInt32(hasDigit) + Convert.ToInt32(hasSymbol);
            return score >= 3; // En az 3 grup varsa güçlü kabul et
        }
    }
}
