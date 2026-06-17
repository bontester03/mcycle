using CycleCare.Application.DTOs;
using FluentValidation;

namespace CycleCare.Application.Validation;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .MaximumLength(128);
        RuleFor(x => x.AverageCycleLength)
            .InclusiveBetween(20, 45)
            .When(x => x.AverageCycleLength.HasValue)
            .WithMessage("Average cycle length should be between 20 and 45 days.");
        RuleFor(x => x.AveragePeriodLength)
            .InclusiveBetween(1, 14)
            .When(x => x.AveragePeriodLength.HasValue)
            .WithMessage("Average period length should be between 1 and 14 days.");
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}
