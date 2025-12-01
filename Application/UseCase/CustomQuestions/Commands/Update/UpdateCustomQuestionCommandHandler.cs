using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.CustomQuestions;
using Domain.DomainErrors;
using MediatR;
using ErrorOr;

namespace Application.UseCase.CustomQuestions.Commands.Update;

public class UpdateCustomQuestionCommandHandler : IRequestHandler<UpdateCustomQuestionCommand, ErrorOr<Unit>>
{
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomQuestionCommandHandler(ICustomQuestionRepository customQuestionRepository, IUnitOfWork unitOfWork)
    {
        _customQuestionRepository = customQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateCustomQuestionCommand request, CancellationToken cancellationToken)
    {
        var customQuestion = await _customQuestionRepository.GetByIdAsync(request.Id, cancellationToken);

        if (customQuestion is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        customQuestion.Update(request.StatementCustom);

        _customQuestionRepository.Update(customQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
