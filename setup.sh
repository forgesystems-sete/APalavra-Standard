#!/usr/bin/env bash
# ═══════════════════════════════════════════════════════════════
#  APalavra.Standard — Script de configuração inicial
#  Uso: chmod +x setup.sh && ./setup.sh
# ═══════════════════════════════════════════════════════════════
set -euo pipefail

# Cores para output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # Sem cor

info()  { echo -e "${BLUE}[INFO]${NC} $*"; }
ok()    { echo -e "${GREEN}[OK]${NC} $*"; }
warn()  { echo -e "${YELLOW}[AVISO]${NC} $*"; }
err()   { echo -e "${RED}[ERRO]${NC} $*"; }

# ── Verificação do .NET SDK ──────────────────────────────────
check_dotnet() {
    info "Verificando .NET SDK 8.0..."
    if command -v dotnet &> /dev/null; then
        DOTNET_VERSION=$(dotnet --version 2>/dev/null || echo "0")
        MAJOR=$(echo "$DOTNET_VERSION" | cut -d. -f1)
        if [ "$MAJOR" -ge 8 ]; then
            ok ".NET SDK $DOTNET_VERSION encontrado."
        else
            err ".NET SDK $DOTNET_VERSION encontrado, mas é necessário a versão 8.0 ou superior."
            err "Instale em: https://dotnet.microsoft.com/download/dotnet/8.0"
            exit 1
        fi
    else
        err ".NET SDK não encontrado. Instale em: https://dotnet.microsoft.com/download/dotnet/8.0"
        exit 1
    fi
}

# ── Restauração e build ──────────────────────────────────────
build_project() {
    info "Restaurando pacotes NuGet..."
    dotnet restore --verbosity minimal
    ok "Pacotes restaurados."

    info "Compilando a solução..."
    dotnet build --configuration Release --no-restore --verbosity minimal
    ok "Compilação concluída com sucesso."
}

# ── Inicialização do banco de dados ──────────────────────────
init_database() {
    info "Inicializando banco de dados SQLite..."
    # O EnsureCreated é executado na primeira inicialização do app.
    # Podemos rodar o projeto brevemente para garantir a criação.
    # Uma forma simples é executar a aplicação e derrubar logo em seguida.
    # Mas vamos apenas confiar no EnsureCreated do Program.cs.
    warn "O banco de dados será criado automaticamente na primeira execução da aplicação."
}

# ── Execução opcional ────────────────────────────────────────
run_app() {
    read -p "Deseja iniciar a aplicação agora? (s/N): " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Ss]$ ]]; then
        info "Iniciando APalavra.Web em http://localhost:5186..."
        dotnet run --project APalavra.Web/APalavra.Web.csproj --urls "http://localhost:5186"
    else
        info "Para iniciar manualmente: cd APalavra.Web && dotnet run"
    fi
}

# ── Main ─────────────────────────────────────────────────────
main() {
    echo ""
    echo "╔══════════════════════════════════════════════╗"
    echo "║   APalavra Standard — Setup Inicial          ║"
    echo "╚══════════════════════════════════════════════╝"
    echo ""

    # Verifica se estamos no diretório raiz (contém APalavra.Web)
    if [ ! -d "APalavra.Web" ]; then
        err "Diretório 'APalavra.Web' não encontrado. Execute este script na raiz do projeto."
        exit 1
    fi

    check_dotnet
    build_project
    init_database

    ok "Setup concluído com sucesso!"
    echo ""
    run_app
}

main "$@"
