
using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.CustomQuestions;
using Domain.DomainErrors;
using MediatR;
using ErrorOr;

namespace Application.UseCase.CustomQuestions.Commands.Delete;

public class DeleteCustomQuestionCommandHandler : IRequestHandler<DeleteCustomQuestionCommand, ErrorOr<Unit>>
{
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCustomQuestionCommandHandler(ICustomQuestionRepository customQuestionRepository, IUnitOfWork unitOfWork)
    {
        _customQuestionRepository = customQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteCustomQuestionCommand request, CancellationToken cancellationToken)
    {
        var customQuestion = await _customQuestionRepository.GetByIdAsync(request.Id, cancellationToken);

        if (customQuestion is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        customQuestion.SoftDelete();

        _customQuestionRepository.Update(customQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
