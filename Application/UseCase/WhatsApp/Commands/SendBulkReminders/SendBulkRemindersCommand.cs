using Application.Abstractions.Messaging;

namespace Application.UseCase.WhatsApp.Commands.SendBulkReminders;

/// <summary>
/// Command para enviar recordatorios masivos a estudiantes con evaluaciones pendientes
/// </summary>
public sealed record SendBulkRemindersCommand(
    Guid? CutId = null,
    Guid? ShiftId = null,
    Guid? ModuleId = null,
    int? BatchSize = 100,
    int? DelayBetweenBatchesMs = 1000
) : ICommand<SendBulkRemindersResponse>;

/// <summary>
/// Respuesta del envío masivo de recordatorios
/// </summary>
public sealed record SendBulkRemindersResponse(
    int TotalStudents,
    int SuccessCount,
    int FailedCount,
    List<string> FailedPhoneNumbers
);
