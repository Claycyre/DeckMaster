using EmailDemo.Models;
using SendGrid;


namespace DeckMaster.Services
{
    public interface IEmailService
    {
        Task<Response> SendSingleEmail(ComposeEmailModel payload);
    }
}
