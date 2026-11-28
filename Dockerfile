# Stage 1: Build & Publish (.NET 10 SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY Observatorio.sln ./
COPY Observatorio.Domain/Observatorio.Domain.csproj Observatorio.Domain/
COPY Observatorio.Application/Observatorio.Application.csproj Observatorio.Application/
COPY Observatorio.Infra/Observatorio.Infra.csproj Observatorio.Infra/
COPY Observatorio.Web/Observatorio.Web.csproj Observatorio.Web/
COPY Observatorio.Tests/Observatorio.Tests.csproj Observatorio.Tests/

RUN dotnet restore Observatorio.Web/Observatorio.Web.csproj

COPY . .
RUN dotnet publish Observatorio.Web/Observatorio.Web.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime enxuto (Alpine)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

# Suporte a cultura pt-BR em Alpine
RUN apk add --no-cache icu-libs tzdata
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false \
    TZ=America/Sao_Paulo \
    ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish ./

# Executa como usuario nao-root (boa pratica Docker/Kubernetes)
USER app
EXPOSE 8080

ENTRYPOINT ["dotnet", "Observatorio.Web.dll"]
