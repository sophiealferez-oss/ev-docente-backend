using Domain.Entities.EvaluationSessions;
using Application.Abstractions.Messaging;
using System;

namespace Application.UseCase.CustomQuestions.Commands.Create;

public record CreateCustomQuestionCommand(
    Guid BaseQuestionAnswerId,
    EvaluationSessionId EvaluationSessionId,
    Guid? ProfessorId,
    string StatementCustom
) : ICommand<Guid>;



