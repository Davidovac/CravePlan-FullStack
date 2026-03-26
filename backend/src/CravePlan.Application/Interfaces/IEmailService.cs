namespace CravePlan.Application.Interfaces;

public interface IEmailService
{
    Task SendInviteAsync(string email, string firstName, string inviteUrl);
}