# syntax=docker/dockerfile:1

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Camada de restore (cache): apenas arquivos de solucao/projeto
COPY global.json CadastroValidation.sln ./
COPY src/CadastroValidation.Domain/*.csproj src/CadastroValidation.Domain/
COPY src/CadastroValidation.Application/*.csproj src/CadastroValidation.Application/
COPY src/CadastroValidation.Infrastructure/*.csproj src/CadastroValidation.Infrastructure/
COPY src/CadastroValidation.Api/*.csproj src/CadastroValidation.Api/
RUN dotnet restore src/CadastroValidation.Api/CadastroValidation.Api.csproj

# Codigo-fonte e publish
COPY src/ src/
RUN dotnet publish src/CadastroValidation.Api/CadastroValidation.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "CadastroValidation.Api.dll"]
