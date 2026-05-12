namespace APalavra.Domain.Interfaces;
public interface IEmailSender
{
    Task EnviarAsync(string destino, string assunto, string corpoHtml);
}
