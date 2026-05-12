using Ganss.Xss;
using DomainSanitizer = APalavra.Domain.Interfaces.IHtmlSanitizer;

namespace APalavra.Infrastructure.Services;

public class HtmlSanitizer : DomainSanitizer
{
    private readonly Ganss.Xss.HtmlSanitizer _sanitizer = new();

    public string Sanitizar(string html) => _sanitizer.Sanitize(html);
}
