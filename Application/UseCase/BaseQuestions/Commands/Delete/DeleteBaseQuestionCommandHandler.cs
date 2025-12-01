using Domain.DomainErrors;
using Domain.Entities.BaseQuestions;

namespace Application.UseCase.BaseQuestions.Commands.Delete;

public class DeleteBaseQuestionCommandHandler : IRequestHandler<DeleteBaseQuestionCommand, ErrorOr<Unit>>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBaseQuestionCommandHandler(IBaseQuestionRepository baseQuestionRepository, IUnitOfWork unitOfWork)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteBaseQuestionCommand request, CancellationToken cancellationToken)
    {
        var baseQuestion = await _baseQuestionRepository.GetById(new BaseQuestionId(request.Id));

        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        baseQuestion.SoftDelete();

        _baseQuestionRepository.Update(baseQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
