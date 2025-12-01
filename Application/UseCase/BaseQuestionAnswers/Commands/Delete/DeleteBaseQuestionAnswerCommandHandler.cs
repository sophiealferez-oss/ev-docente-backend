using Domain.Entities.BaseQuestionAnswers;
using Domain.DomainErrors;

namespace Application.UseCase.BaseQuestionAnswers.Commands.Delete;

public class DeleteBaseQuestionAnswerCommandHandler : IRequestHandler<DeleteBaseQuestionAnswerCommand, ErrorOr<Unit>>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBaseQuestionAnswerCommandHandler(IBaseQuestionAnswerRepository baseQuestionAnswerRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteBaseQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var baseQuestionAnswer = await _baseQuestionAnswerRepository.GetById(new BaseQuestionAnswerId(request.Id));

        if (baseQuestionAnswer is null)
        {
            return Errors.BaseQuestionAnswer.NotFound;
        }

        baseQuestionAnswer.SoftDelete();

        _baseQuestionAnswerRepository.Update(baseQuestionAnswer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
