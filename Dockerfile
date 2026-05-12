FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia csproj e restaura camadas de dependência
COPY ./*.csproj ./
RUN dotnet restore

# Copia o restante e compila
COPY . ./
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

# Cria diretório para dados SQLite persistente
RUN mkdir -p /data
VOLUME /data

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV ConnectionStrings__Default="Data Source=/data/apalavra.db"
EXPOSE 8080

ENTRYPOINT ["dotnet", "APalavra.Web.dll"]
