
Changelog

Todas as mudanças notáveis deste projeto serão documentadas neste arquivo.

O formato é baseado em Keep a Changelog,
e o projeto adere ao Versionamento Semântico.

[1.0.0] - 2025-04-15

Adicionado

· Tema escuro refinado com variáveis CSS e responsividade
· Layout principal com sidebar fixa e área de conteúdo fluida
· Páginas públicas: Home, Palavras (com busca e agrupamento), Livro, Comunidade, Sobre
· Sistema de autenticação via cookie (login, cadastro admin)
· Painel administrativo com dashboard e gerenciamento de palavras/categorias
· Repositórios genéricos com Entity Framework Core (SQLite)
· Serviços de aplicação (PalavraService, AuthService, CategoriaService, NewsletterService)
· Preparação para deploy multi‑plataforma (Render, Fly.io, Railway, IIS)
· Testes unitários e de integração com xUnit

Corrigido

· Normalização de e‑mail ao registrar usuário
· Persistência correta de novas categorias (chamada SaveChanges no repositório)

Segurança

· Senhas armazenadas com BCrypt
· Proteção CSRF em formulários de login e cadastro
· Headers HTTP de segurança (X‑Frame‑Options, X‑Content‑Type‑Options, Referrer‑Policy)

---

