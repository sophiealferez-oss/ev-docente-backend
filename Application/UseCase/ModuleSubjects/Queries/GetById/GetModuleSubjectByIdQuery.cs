using Application.UseCase.ModuleSubjects.Responses;

namespace Application.UseCase.ModuleSubjects.Queries.GetById;

public record GetModuleSubjectByIdQuery(Guid Id) : IRequest<ErrorOr<ModuleSubjectResponse>>;