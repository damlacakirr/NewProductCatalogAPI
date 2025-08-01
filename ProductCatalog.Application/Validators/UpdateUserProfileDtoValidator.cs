using FluentValidation;
using ProductCatalog.Application.Dtos.Auth;
using ProductCatalog.Application.Dtos.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Validators
{
    public class UpdateUserProfileDtoValidator : AbstractValidator<UpdateUserProfileDto>
    {
        public UpdateUserProfileDtoValidator()
        {
            // Email boş değilse kontrol et (isteğe bağlı güncelleme)
            When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
            {
                RuleFor(x => x.Email)
                    .Must(IsValidEmail).WithMessage("Email '@' içermeli ve gmail.com, hotmail.com, icloud.com, outlook.com ile bitmelidir.");
            });

            // Şifre boş değilse kontrol et (isteğe bağlı güncelleme)
            When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
            {
                RuleFor(x => x.Password)
                    .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
                    .Must(HasStrongPattern).WithMessage("Zayıf şifre: büyük harf, küçük harf, rakam ve sembol içermelidir.");
            });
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
            return score >= 3;
        }
    }
}

