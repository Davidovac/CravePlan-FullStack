using CravePlan.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CravePlan.Infrastructure.Identity;

public sealed class StubEmailService : IEmailService
{
    private readonly ILogger<StubEmailService> _logger;

    public StubEmailService(ILogger<StubEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendInviteAsync(string email, string firstName, string inviteUrl)
    {
        _logger.LogInformation(
            "Invite email requested for {Email} ({FirstName}). Invite URL: {InviteUrl}",
            email,
            firstName,
            inviteUrl);

        return Task.CompletedTask;
    }
}