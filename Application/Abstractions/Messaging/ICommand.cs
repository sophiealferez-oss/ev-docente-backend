using MediatR;
using ErrorOr;

namespace Application.Abstractions.Messaging;

public interface ICommand : IRequest<ErrorOr<Unit>>
{
}

public interface ICommand<TResponse> : IRequest<ErrorOr<TResponse>>
{
}
