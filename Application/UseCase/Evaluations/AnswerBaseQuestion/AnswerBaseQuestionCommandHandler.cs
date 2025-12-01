using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using ErrorOr;
using Domain.ValueObjects;

namespace Application.UseCase.Evaluations.AnswerBaseQuestion;

internal sealed class AnswerBaseQuestionCommandHandler : ICommandHandler<AnswerBaseQuestionCommand, Guid>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AnswerBaseQuestionCommandHandler(
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        IBaseQuestionRepository baseQuestionRepository,
        IUnitOfWork unitOfWork)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _baseQuestionRepository = baseQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(AnswerBaseQuestionCommand request, CancellationToken cancellationToken)
    {
        var evaluationSessionId = new EvaluationSessionId(request.EvaluationSessionId);
        var baseQuestionId = new BaseQuestionId(request.BaseQuestionId);

        // Validar que no se pueda responder la misma pregunta base dos veces en la misma sesión
        var alreadyExists = await _baseQuestionAnswerRepository.AlreadyExists(evaluationSessionId, baseQuestionId);
        if (alreadyExists)
        {
            return Errors.BaseQuestionAnswer.AlreadyExists;
        }

        // Obtener la pregunta base para verificar su tipo
        var baseQuestion = await _baseQuestionRepository.GetById(baseQuestionId);
        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        // Validar y crear los ValueObjects correspondientes
        Score? scoreValue = null;
        if (request.Score != null)
        {
            var scoreResult = Score.Create(request.Score.Value);
            if (scoreResult.IsError)
            {
                return scoreResult.Errors;
            }
            scoreValue = scoreResult.Value;
        }

        bool isTextQuestion = baseQuestion.QuestionType == QuestionType.Text;

        // Validar que se proporcione el tipo de respuesta correcto según el tipo de pregunta
        if (!isTextQuestion && request.Score == null)
        {
            return Error.Validation(
                "AnswerBaseQuestion.ScoreRequired",
                "Score is required for score-based questions.");
        }

        StudentAnswerText studentAnswerValue;

        if (isTextQuestion)
        {
            // Para preguntas de texto, se requiere justificación
            if (string.IsNullOrWhiteSpace(request.StudentAnswer))
            {
                return Errors.BaseQuestionAnswer.AnswerCannotBeEmpty;
            }

            var studentAnswerResult = StudentAnswerText.Create(request.StudentAnswer);
            if (studentAnswerResult.IsError)
            {
                return studentAnswerResult.Errors;
            }
            studentAnswerValue = studentAnswerResult.Value;
        }
        else // Pregunta de tipo rating
        {
            // Para preguntas de tipo rating, creamos StudentAnswerText independientemente de la calificación
            // Si el usuario proporciona justificación, la usamos; si no, usamos un espacio como valor por defecto
            if (!string.IsNullOrWhiteSpace(request.StudentAnswer))
            {
                var studentAnswerResult = StudentAnswerText.Create(request.StudentAnswer);
                if (studentAnswerResult.IsError)
                {
                    return studentAnswerResult.Errors;
                }
                studentAnswerValue = studentAnswerResult.Value;
            }
            else
            {
                // Si no se proporciona justificación, creamos un StudentAnswerText con un espacio
                var studentAnswerResult = StudentAnswerText.Create(" ");
                if (studentAnswerResult.IsError)
                {
                    return studentAnswerResult.Errors;
                }
                studentAnswerValue = studentAnswerResult.Value;
            }
        }

        // Crear la entidad usando el método de fábrica
        var answerResult = BaseQuestionAnswer.Create(
            new BaseQuestionAnswerId(Guid.NewGuid()),
            evaluationSessionId,
            baseQuestionId,
            scoreValue,
            studentAnswerValue);

        if (answerResult.IsError)
        {
            return answerResult.Errors;
        }

        var answer = answerResult.Value;

        _baseQuestionAnswerRepository.Add(answer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return answer.Id.Value;
    }
}
