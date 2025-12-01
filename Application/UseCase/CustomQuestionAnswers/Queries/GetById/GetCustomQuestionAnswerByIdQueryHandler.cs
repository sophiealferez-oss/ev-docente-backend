using Domain.Entities.CustomQuestionAnswers;

using Domain.DomainErrors;

namespace Application.UseCase.CustomQuestionAnswers.Queries.GetById;

public class GetCustomQuestionAnswerByIdQueryHandler : IRequestHandler<GetCustomQuestionAnswerByIdQuery, ErrorOr<CustomQuestionAnswerResponse>>
{
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;

    public GetCustomQuestionAnswerByIdQueryHandler(ICustomQuestionAnswerRepository customQuestionAnswerRepository)
    {
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
    }

    public async Task<ErrorOr<CustomQuestionAnswerResponse>> Handle(GetCustomQuestionAnswerByIdQuery request, CancellationToken cancellationToken)
    {
        var customQuestionAnswer = await _customQuestionAnswerRepository.GetById(new CustomQuestionAnswerId(request.Id));

        if (customQuestionAnswer is null)
        {
            return Errors.CustomQuestionAnswer.NotFound;
        }

        return new CustomQuestionAnswerResponse(
            customQuestionAnswer.Id.Value,
            customQuestionAnswer.EvaluationSessionId.Value,
            customQuestionAnswer.CustomQuestionId.Value,
            customQuestionAnswer.StudentAnswer?.Value,
            customQuestionAnswer.IsDeleted // Added
        );
    }
}
