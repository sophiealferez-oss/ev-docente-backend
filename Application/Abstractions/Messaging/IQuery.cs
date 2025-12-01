using MediatR;
using ErrorOr;

namespace Application.Abstractions.Messaging
{
    public interface IQuery<TResponse> : IRequest<ErrorOr<TResponse>>
    {
    }
}
