using Domain.Entities.CustomQuestionAnswers;

using Domain.DomainErrors;

namespace Application.UseCase.CustomQuestionAnswers.Commands.Delete;

public class DeleteCustomQuestionAnswerCommandHandler : IRequestHandler<DeleteCustomQuestionAnswerCommand, ErrorOr<Unit>>
{
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomQuestionAnswerCommandHandler(ICustomQuestionAnswerRepository customQuestionAnswerRepository, IUnitOfWork unitOfWork)
    {
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteCustomQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var customQuestionAnswer = await _customQuestionAnswerRepository.GetById(new CustomQuestionAnswerId(request.Id));

        if (customQuestionAnswer is null)
        {
            return Errors.CustomQuestionAnswer.NotFound;
        }

        customQuestionAnswer.SoftDelete();

        _customQuestionAnswerRepository.Update(customQuestionAnswer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
