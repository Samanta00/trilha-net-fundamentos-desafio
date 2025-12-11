# =========================
# ETAPA 1 — BUILD
# =========================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia apenas o arquivo .csproj primeiro
COPY *.csproj ./

# Restaura dependências
RUN dotnet restore

# Copia todo o restante do código
COPY . .

# Publica em modo Release
RUN dotnet publish -c Release -o /app


# =========================
# ETAPA 2 — RUNTIME
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "DesafioFundamentos.dll"]
