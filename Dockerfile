# ── Étape 1 : Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier le fichier projet et restaurer les dépendances
COPY TodoApi.csproj .
RUN dotnet restore

# Copier tout le code source et compiler
COPY . .
RUN dotnet publish -c Release -o /app/publish

# ── Étape 2 : Image finale (légère) ──────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copier les fichiers compilés depuis l'étape build
COPY --from=build /app/publish .

# L'API écoutera sur le port 8080
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TodoApi.dll"]
