using Domain.DomainErrors;
using Domain.Entities.BaseQuestions;
using ErrorOr;
using Domain.ValueObjects.Texts;

namespace Application.UseCase.BaseQuestions.Commands.Create;

public class CreateBaseQuestionCommandHandler : IRequestHandler<CreateBaseQuestionCommand, ErrorOr<Guid>>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBaseQuestionCommandHandler(IBaseQuestionRepository baseQuestionRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateBaseQuestionCommand request, CancellationToken cancellationToken)
    {
        // Validar y crear los ValueObjects correspondientes
        var statementResult = BaseQuestionText.Create(request.Statement);
        if (statementResult.IsError)
        {
            return statementResult.Errors;
        }

        var alreadyExists = await _baseQuestionRepository.AlreadyExists(request.Statement);

        if (alreadyExists)
        {
            return Errors.BaseQuestion.AlreadyExists;
        }

        // Crear la entidad usando el método de fábrica
        var baseQuestionResult = BaseQuestion.Create(
            new BaseQuestionId(Guid.NewGuid()),
            request.Statement,
            request.Order,
            request.QuestionType,
            request.CutNumber
        );

        if (baseQuestionResult.IsError)
        {
            return baseQuestionResult.Errors;
        }

        var baseQuestion = baseQuestionResult.Value;

        _baseQuestionRepository.Add(baseQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return baseQuestion.Id.Value;
    }
}
