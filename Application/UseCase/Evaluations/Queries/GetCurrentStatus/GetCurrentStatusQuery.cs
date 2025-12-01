using Application.Abstractions.Messaging;

namespace Application.UseCase.Evaluations.Queries.GetCurrentStatus;

public record GetCurrentStatusQuery(
    Guid StudentId
) : IQuery<GetCurrentStatusResponse>;

public record GetCurrentStatusResponse(
    Guid? CurrentSessionId,
    int? CurrentCutNumber,
    string? CurrentSubjectName,
    DateTime? NextEvaluationDateTime,
    string Status,
    string? Message
);

