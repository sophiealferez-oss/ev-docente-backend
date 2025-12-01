using Domain.DomainErrors;
using Domain.Entities.BaseQuestions;


namespace Application.UseCase.BaseQuestions.Commands.Update;

public class UpdateBaseQuestionCommandHandler : IRequestHandler<UpdateBaseQuestionCommand, ErrorOr<Unit>>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBaseQuestionCommandHandler(IBaseQuestionRepository baseQuestionRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateBaseQuestionCommand request, CancellationToken cancellationToken)
    {
        var baseQuestion = await _baseQuestionRepository.GetById(new BaseQuestionId(request.Id));

        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        baseQuestion.Update(request.Statement);

        _baseQuestionRepository.Update(baseQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
