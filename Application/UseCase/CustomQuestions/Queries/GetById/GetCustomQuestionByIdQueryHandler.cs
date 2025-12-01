using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.CustomQuestions;
using Domain.DomainErrors;
using MediatR;
using ErrorOr;

namespace Application.UseCase.CustomQuestions.Queries.GetById;

public class GetCustomQuestionByIdQueryHandler : IRequestHandler<GetCustomQuestionByIdQuery, ErrorOr<CustomQuestionResponse>>
{
    private readonly ICustomQuestionRepository _customQuestionRepository;

    public GetCustomQuestionByIdQueryHandler(ICustomQuestionRepository customQuestionRepository)
    {
        _customQuestionRepository = customQuestionRepository;
    }

    public async Task<ErrorOr<CustomQuestionResponse>> Handle(GetCustomQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        var customQuestion = await _customQuestionRepository.GetByIdAsync(request.Id, cancellationToken);

        if (customQuestion is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        return new CustomQuestionResponse(
            customQuestion.Id.Value,
            customQuestion.BaseQuestionAnswerId.Value,
            customQuestion.ProfessorId?.Value,
            customQuestion.StatementCustom.Value,
            customQuestion.IsDeleted
        );
    }
}
