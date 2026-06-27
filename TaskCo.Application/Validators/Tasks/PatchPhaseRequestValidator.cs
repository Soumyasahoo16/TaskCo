namespace TaskCo.Application.Validators.Tasks;

using FluentValidation;
using TaskCo.Application.DTOs.Tasks;

public sealed class PatchPhaseRequestValidator : AbstractValidator<PatchPhaseRequest>
{
    public PatchPhaseRequestValidator()
    {
        RuleFor(x => x.Phase).IsInEnum();
    }
}
