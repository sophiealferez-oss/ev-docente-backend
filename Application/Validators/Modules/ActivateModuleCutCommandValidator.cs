using Application.UseCase.Modules.Commands.ActivateCut;
using FluentValidation;

namespace Application.Validators.Modules;

/// <summary>
/// Validador para el comando de activación masiva de cortes de módulo.
/// </summary>
public class ActivateModuleCutCommandValidator : AbstractValidator<ActivateModuleCutCommand>
{
    public ActivateModuleCutCommandValidator()
    {
        RuleFor(x => x.ModuleId)
            .NotEmpty()
            .WithMessage("El ID del módulo es requerido.");

        RuleFor(x => x.CutNumber)
            .InclusiveBetween(1, 3)
            .WithMessage("El número de corte debe estar entre 1 y 3.");

        RuleFor(x => x.ShiftId)
            .NotEmpty()
            .WithMessage("El ID de la jornada es requerido.");

        RuleFor(x => x.ScheduledDate)
            .NotEmpty()
            .WithMessage("La fecha programada es requerida.")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today.AddDays(-1)))
            .WithMessage("La fecha programada no puede ser en el pasado.");

        RuleFor(x => x.Schedules)
            .NotNull()
            .WithMessage("La lista de horarios es requerida.")
            .Must(s => s != null && s.Count == 2)
            .WithMessage("Debe proporcionar exactamente 2 horarios, uno para cada materia del módulo.");

        RuleForEach(x => x.Schedules)
            .SetValidator(new SubjectScheduleDtoValidator());

        // Validar que los SubjectOrder son únicos (1 y 2)
        RuleFor(x => x.Schedules)
            .Must(schedules => schedules != null && 
                  schedules.Select(s => s.SubjectOrder).Distinct().Count() == schedules.Count)
            .WithMessage("Los valores de SubjectOrder deben ser únicos.")
            .When(x => x.Schedules != null && x.Schedules.Count > 0);

        // Validar que contiene SubjectOrder 1 y 2
        RuleFor(x => x.Schedules)
            .Must(schedules => schedules != null && 
                  schedules.Any(s => s.SubjectOrder == 1) && 
                  schedules.Any(s => s.SubjectOrder == 2))
            .WithMessage("Debe incluir horarios para SubjectOrder 1 y 2.")
            .When(x => x.Schedules != null && x.Schedules.Count == 2);
    }
}

/// <summary>
/// Validador para el DTO de horario de materia.
/// </summary>
public class SubjectScheduleDtoValidator : AbstractValidator<SubjectScheduleDto>
{
    public SubjectScheduleDtoValidator()
    {
        RuleFor(x => x.SubjectOrder)
            .InclusiveBetween(1, 2)
            .WithMessage("SubjectOrder debe ser 1 o 2 (cada módulo tiene exactamente 2 materias).");

        RuleFor(x => x.ClassStartTime)
            .NotEmpty()
            .WithMessage("La hora de inicio de clase es requerida.");

        RuleFor(x => x.ClassEndTime)
            .NotEmpty()
            .WithMessage("La hora de fin de clase es requerida.")
            .GreaterThan(x => x.ClassStartTime)
            .WithMessage("La hora de fin debe ser posterior a la hora de inicio.");

        RuleFor(x => x.EvaluationSendMinutesBefore)
            .InclusiveBetween(5, 10)
            .WithMessage("EvaluationSendMinutesBefore debe estar entre 5 y 10 minutos.");
    }
}
