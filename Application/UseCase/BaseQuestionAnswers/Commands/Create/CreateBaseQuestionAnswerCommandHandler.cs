using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using ErrorOr;
using Domain.ValueObjects;

namespace Application.UseCase.BaseQuestionAnswers.Commands.Create;

public class CreateBaseQuestionAnswerCommandHandler : IRequestHandler<CreateBaseQuestionAnswerCommand, ErrorOr<Guid>>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBaseQuestionAnswerCommandHandler(IBaseQuestionAnswerRepository baseQuestionAnswerRepository, IEvaluationSessionRepository evaluationSessionRepository, IBaseQuestionRepository baseQuestionRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _baseQuestionRepository = baseQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateBaseQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.EvaluationSessionId), cancellationToken);
        if (evaluationSession is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        var baseQuestion = await _baseQuestionRepository.GetById(new BaseQuestionId(request.BaseQuestionId));
        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        var alreadyExists = await _baseQuestionAnswerRepository.AlreadyExists(
            new EvaluationSessionId(request.EvaluationSessionId),
            new BaseQuestionId(request.BaseQuestionId));

        if (alreadyExists)
        {
            return Errors.BaseQuestionAnswer.AlreadyExists;
        }

        // Validar y crear los ValueObjects correspondientes
        var scoreResult = Score.Create(request.Score);
        if (scoreResult.IsError)
        {
            return scoreResult.Errors;
        }

        var studentAnswerResult = StudentAnswerText.Create(request.StudentAnswer ?? string.Empty);
        if (studentAnswerResult.IsError)
        {
            return studentAnswerResult.Errors;
        }

        // Crear la entidad usando el método de fábrica
        var baseQuestionAnswerResult = BaseQuestionAnswer.Create(
            BaseQuestionAnswerId.CreateUnique(),
            new EvaluationSessionId(request.EvaluationSessionId),
            new BaseQuestionId(request.BaseQuestionId),
            scoreResult.Value,
            studentAnswerResult.Value
        );

        if (baseQuestionAnswerResult.IsError)
        {
            return baseQuestionAnswerResult.Errors;
        }

        var baseQuestionAnswer = baseQuestionAnswerResult.Value;

        _baseQuestionAnswerRepository.Add(baseQuestionAnswer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return baseQuestionAnswer.Id.Value;
    }
}
