using ErrorOr;

namespace Domain.Abstractions;

public interface IEmailService
{
    Task<ErrorOr<bool>> SendEmailAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
