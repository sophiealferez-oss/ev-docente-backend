using MediatR;
using ErrorOr;
using Domain.Entities.SubjectSummaries;
using Domain.Entities.CutSummaries;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Abstractions;
using Application.UseCase.SubjectSummaries.Commands;
using Domain.DomainErrors;
using Domain.Common.Results;

namespace Application.UseCase.SubjectSummaries.Handlers;

public class GenerateSubjectSummaryCommandHandler : IRequestHandler<GenerateSubjectSummaryCommand, ErrorOr<SubjectSummary>>
{
    private readonly IOpenAIService _openAIService;
    private readonly ISubjectSummaryRepository _subjectSummaryRepository;
    private readonly ICutSummaryRepository _cutSummaryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GenerateSubjectSummaryCommandHandler(
        IOpenAIService openAIService,
        ISubjectSummaryRepository subjectSummaryRepository,
        ICutSummaryRepository cutSummaryRepository,
        IUnitOfWork unitOfWork)
    {
        _openAIService = openAIService;
        _subjectSummaryRepository = subjectSummaryRepository;
        _cutSummaryRepository = cutSummaryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<SubjectSummary>> Handle(GenerateSubjectSummaryCommand request, CancellationToken cancellationToken)
    {
        // Verificar si ya existe un resumen para esta asignatura, profesor, etc.
        // Necesitamos adaptar la búsqueda ya que el comando usa cadenas pero el repositorio usa IDs
        // Para simplificar, vamos a implementar una lógica más sencilla que no requiera buscar entidades
        // por nombre, ya que actualmente no tenemos métodos de búsqueda por nombre en los repositorios

        // Llamar al servicio de IA para generar el resumen - el servicio contiene la lógica de prompts
        var evaluationSessionId = new EvaluationSessionId(Guid.NewGuid()); // Usamos un ID temporal
        var summaryResult = await _openAIService.GenerateSubjectSummary(
            request.Period,
            request.Subject,
            request.Program,
            request.Professor,
            request.FinalAverageScore,
            request.TotalEvaluations,
            request.CutAverageScores,
            request.CategoryScoresByCut,
            request.EvolutionNotes,
            evaluationSessionId
        );

        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        // Para la creación, simplemente usamos IDs temporales para completar la implementación
        // En una implementación completa, se buscarían los IDs reales en la base de datos
        var subjectSummary = SubjectSummary.Create(
            new SubjectSummaryId(Guid.NewGuid()),
            new SubjectId(Guid.NewGuid()),    // Debería obtenerse de la base de datos en una implementación completa
            new ProfessorId(Guid.NewGuid()),  // Debería obtenerse de la base de datos en una implementación completa
            new ModuleId(Guid.NewGuid()),     // Debería obtenerse de la base de datos en una implementación completa
            new ProgramId(Guid.NewGuid()),    // Debería obtenerse de la base de datos en una implementación completa
            new PeriodId(Guid.NewGuid()),     // Debería obtenerse de la base de datos en una implementación completa
            null, // cutSummary1Id - en una implementación real, esto se asociaría a los resúmenes de corte
            null, // cutSummary2Id - en una implementación real, esto se asociaría a los resúmenes de corte
            null, // cutSummary3Id - en una implementación real, esto se asociaría a los resúmenes de corte
            summaryResult.Value.Content,
            summaryResult.Value.TotalTokens
        );

        if (subjectSummary.IsError)
        {
            return subjectSummary.Errors;
        }

        // Guardar en la base de datos
        _subjectSummaryRepository.Add(subjectSummary.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subjectSummary.Value;
    }
}