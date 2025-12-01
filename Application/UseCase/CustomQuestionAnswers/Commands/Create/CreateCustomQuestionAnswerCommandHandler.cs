using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using MediatR;
using ErrorOr;
using Domain.ValueObjects;

namespace Application.UseCase.CustomQuestionAnswers.Commands.Create;

public class CreateCustomQuestionAnswerCommandHandler : IRequestHandler<CreateCustomQuestionAnswerCommand, ErrorOr<Guid>>
{
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomQuestionAnswerCommandHandler(ICustomQuestionAnswerRepository customQuestionAnswerRepository, IEvaluationSessionRepository evaluationSessionRepository, ICustomQuestionRepository customQuestionRepository, IUnitOfWork unitOfWork)
    {
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _customQuestionRepository = customQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateCustomQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.EvaluationSessionId), cancellationToken);
        if (evaluationSession is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        var customQuestion = await _customQuestionRepository.GetByIdAsync(new CustomQuestionId(request.CustomQuestionId), cancellationToken);
        if (customQuestion is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        var alreadyExists = await _customQuestionAnswerRepository.AlreadyExists(
            new EvaluationSessionId(request.EvaluationSessionId),
            new CustomQuestionId(request.CustomQuestionId));

        if (alreadyExists)
        {
            return Errors.CustomQuestionAnswer.AlreadyExists;
        }

        // Validar y crear el ValueObject para la respuesta del estudiante
        var studentAnswerResult = StudentAnswerText.Create(request.StudentAnswer ?? string.Empty);
        if (studentAnswerResult.IsError)
        {
            return studentAnswerResult.Errors;
        }

        // Crear la entidad usando el método de fábrica
        var customQuestionAnswerResult = CustomQuestionAnswer.Create(
            new CustomQuestionAnswerId(Guid.NewGuid()),
            new EvaluationSessionId(request.EvaluationSessionId),
            new CustomQuestionId(request.CustomQuestionId),
            request.StudentAnswer
        );

        if (customQuestionAnswerResult.IsError)
        {
            return customQuestionAnswerResult.Errors;
        }

        var customQuestionAnswer = customQuestionAnswerResult.Value;

        _customQuestionAnswerRepository.Add(customQuestionAnswer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customQuestionAnswer.Id.Value;
    }
}
