using APalavra.Domain.Interfaces;

namespace APalavra.Infrastructure.Services;

public class SmtpEmailSender : IEmailSender
{
    public async Task EnviarAsync(string destino, string assunto, string corpoHtml)
    {
        // Implemente com SMTP real (System.Net.Mail.SmtpClient)
        await Task.CompletedTask;
    }
}
