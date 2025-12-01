using Domain.Entities.BaseQuestionAnswers;
using Domain.DomainErrors;
using ErrorOr;
using Domain.ValueObjects;

namespace Application.UseCase.BaseQuestionAnswers.Commands.Update;

public class UpdateBaseQuestionAnswerCommandHandler : IRequestHandler<UpdateBaseQuestionAnswerCommand, ErrorOr<Unit>>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBaseQuestionAnswerCommandHandler(IBaseQuestionAnswerRepository baseQuestionAnswerRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateBaseQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var baseQuestionAnswer = await _baseQuestionAnswerRepository.GetById(new BaseQuestionAnswerId(request.Id));

        if (baseQuestionAnswer is null)
        {
            return Errors.BaseQuestionAnswer.NotFound;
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

        var studentAnswerResult = StudentAnswerText.Create(request.StudentAnswer ?? string.Empty);
        if (studentAnswerResult.IsError)
        {
            return studentAnswerResult.Errors;
        }

        // Actualizar la entidad con validación
        var updateResult = baseQuestionAnswer.Update(scoreValue, studentAnswerResult.Value);
        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        _baseQuestionAnswerRepository.Update(baseQuestionAnswer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
