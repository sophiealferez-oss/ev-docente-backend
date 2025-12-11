using Application.UseCase.WhatsApp.Commands.SendBulkReminders;
using Hangfire;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

/// <summary>
/// Job para enviar recordatorios masivos de evaluación por WhatsApp.
/// Puede ser disparado manualmente desde el API o programado para ejecutarse periódicamente.
/// </summary>
public class BulkReminderJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<BulkReminderJob> _logger;

    public BulkReminderJob(
        IMediator mediator,
        ILogger<BulkReminderJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Envía recordatorios a todos los estudiantes con evaluaciones pendientes
    /// </summary>
    [Queue("whatsapp")]
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 900 })]
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting bulk reminder job at {Time}", DateTime.UtcNow);

        try
        {
            var command = new SendBulkRemindersCommand();

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsError)
            {
                _logger.LogError(
                    "Bulk reminder job failed: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Bulk reminder job completed. Total: {Total}, Success: {Success}, Failed: {Failed}",
                    result.Value.TotalStudents,
                    result.Value.SuccessCount,
                    result.Value.FailedCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reminder job");
            throw;
        }
    }

    /// <summary>
    /// Envía recordatorios para un corte específico
    /// </summary>
    [Queue("whatsapp")]
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 900 })]
    public async Task ExecuteForCutAsync(Guid cutId, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting bulk reminder job for cut {CutId} at {Time}",
            cutId,
            DateTime.UtcNow);

        try
        {
            var command = new SendBulkRemindersCommand(CutId: cutId);

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsError)
            {
                _logger.LogError(
                    "Bulk reminder job for cut {CutId} failed: {Errors}",
                    cutId,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Bulk reminder job for cut {CutId} completed. Total: {Total}, Success: {Success}, Failed: {Failed}",
                    cutId,
                    result.Value.TotalStudents,
                    result.Value.SuccessCount,
                    result.Value.FailedCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reminder job for cut {CutId}", cutId);
            throw;
        }
    }

    /// <summary>
    /// Envía recordatorios para una jornada específica
    /// </summary>
    [Queue("whatsapp")]
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 900 })]
    public async Task ExecuteForShiftAsync(Guid shiftId, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting bulk reminder job for shift {ShiftId} at {Time}",
            shiftId,
            DateTime.UtcNow);

        try
        {
            var command = new SendBulkRemindersCommand(ShiftId: shiftId);

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsError)
            {
                _logger.LogError(
                    "Bulk reminder job for shift {ShiftId} failed: {Errors}",
                    shiftId,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Bulk reminder job for shift {ShiftId} completed. Total: {Total}, Success: {Success}, Failed: {Failed}",
                    shiftId,
                    result.Value.TotalStudents,
                    result.Value.SuccessCount,
                    result.Value.FailedCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reminder job for shift {ShiftId}", shiftId);
            throw;
        }
    }

    /// <summary>
    /// Envía recordatorios para un módulo específico
    /// </summary>
    [Queue("whatsapp")]
    [AutomaticRetry(Attempts = 3, DelaysInSeconds = new[] { 60, 300, 900 })]
    public async Task ExecuteForModuleAsync(Guid moduleId, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting bulk reminder job for module {ModuleId} at {Time}",
            moduleId,
            DateTime.UtcNow);

        try
        {
            var command = new SendBulkRemindersCommand(ModuleId: moduleId);

            var result = await _mediator.Send(command, cancellationToken);

            if (result.IsError)
            {
                _logger.LogError(
                    "Bulk reminder job for module {ModuleId} failed: {Errors}",
                    moduleId,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Bulk reminder job for module {ModuleId} completed. Total: {Total}, Success: {Success}, Failed: {Failed}",
                    moduleId,
                    result.Value.TotalStudents,
                    result.Value.SuccessCount,
                    result.Value.FailedCount);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reminder job for module {ModuleId}", moduleId);
            throw;
        }
    }
}
