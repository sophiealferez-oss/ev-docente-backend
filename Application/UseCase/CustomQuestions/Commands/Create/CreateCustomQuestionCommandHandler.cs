using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Professors;
using Domain.Entities.BaseQuestionAnswers;
using ErrorOr;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCase.CustomQuestions.Commands.Create;

public class CreateCustomQuestionCommandHandler : ICommandHandler<CreateCustomQuestionCommand, Guid>
{
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomQuestionCommandHandler(ICustomQuestionRepository customQuestionRepository, IUnitOfWork unitOfWork)
    {
        _customQuestionRepository = customQuestionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateCustomQuestionCommand request, CancellationToken cancellationToken)
    {
        ProfessorId? professorId = request.ProfessorId.HasValue ? new ProfessorId(request.ProfessorId.Value) : null;

        var customQuestionResult = CustomQuestion.Create(
            new CustomQuestionId(Guid.NewGuid()),
            new BaseQuestionAnswerId(request.BaseQuestionAnswerId),
            request.EvaluationSessionId,
            professorId,
            request.StatementCustom
        );

        if (customQuestionResult.IsError)
        {
            return customQuestionResult.Errors;
        }

        var customQuestion = customQuestionResult.Value;

        if (await _customQuestionRepository.AlreadyExists(new BaseQuestionAnswerId(request.BaseQuestionAnswerId), request.StatementCustom))
        {
            return Error.Conflict("CustomQuestion.AlreadyExists", "The custom question already exists.");
        }

        _customQuestionRepository.Add(customQuestion);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customQuestion.Id.Value;
    }
}
