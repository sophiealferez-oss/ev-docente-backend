using Application.Abstractions.Messaging;

namespace Application.UseCase.ShiftSchedules.Commands.Close;

public sealed record CloseShiftScheduleCommand(Guid ShiftScheduleId) : ICommand<Success>;


