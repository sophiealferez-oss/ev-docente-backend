
using Application.UseCase.Cuts.Commands.Create;


namespace Application.Validators.Cuts;

public class CreateCutCommandValidator : AbstractValidator<CreateCutCommand>
{
    public CreateCutCommandValidator()
    {
        RuleFor(x => x.SubjectId).NotEmpty();
        RuleFor(x => x.CutNumber).NotEmpty().GreaterThan(0);
    }
}
