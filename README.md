# 📖 APalavra Standard

Um espaço dedicado à Palavra de Deus, com reflexões para edificação espiritual.  
Projeto ASP.NET Core 8 usando Razor Pages, com tema escuro e sidebar responsiva.

![Versão](https://img.shields.io/badge/version-1.0.0-blue)
![Plataforma](https://img.shields.io/badge/platform-ASP.NET%20Core%208-purple)

---

## ✨ Funcionalidades

- **Páginas públicas:** Início, Palavras (agrupadas por categoria), Livro completo, Comunidade (Telegram), Sobre
- **Administração restrita:** Login com cookie, Dashboard com métricas, CRUD de palavras e categorias
- **Autenticação segura:** Senhas hasheadas com BCrypt, proteção CSRF
- **Tema escuro:** Design moderno, tipografia Georgia, variáveis CSS
- **Newsletter:** Envio de e-mails (simulação SMTP — implemente seu próprio servidor)

---

## 🛠️ Tecnologias

| Camada          | Tecnologia                    |
|-----------------|-------------------------------|
| Backend         | ASP.NET Core 8 (Razor Pages)  |
| ORM             | Entity Framework Core (SQLite)|
| Frontend        | HTML5, CSS3, jQuery (opcional)|
| Autenticação    | Cookie Authentication         |
| Validação       | Data Annotations + jQuery Validate Unobtrusive |
| Testes          | xUnit (integração e unitários)|

---

## 🚀 Como executar localmente

```bash
cd APalavra.Web
dotnet run
```

Acesse http://localhost:5186.

Acesso administrativo:
E-mail: admin@apalavra.com
Senha: Admin@123! (altere em produção)

---

☁️ Deploy

O projeto já contém configurações para:

· Render (render.yaml) — com disco persistente para SQLite
· Fly.io (fly.toml) — com mount de volume
· Railway (railway.json) — deploy via Nixpacks
· MonsterASP / IIS (web.config) — hospedagem Windows
· Docker (Dockerfile) — container pronto para qualquer nuvem

Para cada plataforma, siga as instruções oficiais de deploy a partir do repositório.

---

📚 Estrutura do Projeto

```
APalavra.Standard/
├── APalavra.Domain/          # Entidades e interfaces
├── APalavra.Application/     # Serviços de aplicação
├── APalavra.Infrastructure/  # Acesso a dados (EF Core), serviços de e-mail
├── APalavra.Tests/           # Testes unitários/integração
├── APalavra.Web/             # Projeto web (Razor Pages, wwwroot)
│   ├── Pages/                # Páginas Razor (.cshtml)
│   ├── wwwroot/css/          # Estilos (app.css)
│   └── Program.cs            # Configuração do app
```

---

📄 Licença

Este projeto é de uso livre para fins religiosos e educacionais.
“Lâmpada para os meus pés é tua palavra, e luz para o meu caminho.” — Salmos 119:105
