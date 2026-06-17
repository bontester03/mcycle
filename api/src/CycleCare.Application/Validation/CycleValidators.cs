using CycleCare.Application.DTOs;
using FluentValidation;

namespace CycleCare.Application.Validation;

public class CreateCycleRequestValidator : AbstractValidator<CreateCycleRequest>
{
    public CreateCycleRequestValidator()
    {
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public class UpdateCycleRequestValidator : AbstractValidator<UpdateCycleRequest>
{
    public UpdateCycleRequestValidator()
    {
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public class CreateDailyLogRequestValidator : AbstractValidator<CreateDailyLogRequest>
{
    public CreateDailyLogRequestValidator()
    {
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.FlowIntensity).IsInEnum();
        RuleFor(x => x.Mood).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public class UpdateDailyLogRequestValidator : AbstractValidator<UpdateDailyLogRequest>
{
    public UpdateDailyLogRequestValidator()
    {
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.FlowIntensity).IsInEnum();
        RuleFor(x => x.Mood).MaximumLength(100);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
