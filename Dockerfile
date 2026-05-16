# 1. Usar la imagen de SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 2. REEMPLAZO: Copiar tus archivos .csproj
COPY ["GestionVeterinaria.Api/GestionVeterinaria.Api.csproj", "GestionVeterinaria.Api/"]
COPY ["GestionVeterinaria.Infrastructure/GestionVeterinaria.Infrastructure.csproj", "GestionVeterinaria.Infrastructure/"]
COPY ["GestionVeterinaria.Domain/GestionVeterinaria.Domain.csproj", "GestionVeterinaria.Domain/"]

# 3. Restaurar
RUN dotnet restore "GestionVeterinaria.Api/GestionVeterinaria.Api.csproj"

# 4. Copiar todo el resto del código
COPY . .
WORKDIR "/src/GestionVeterinaria.Api"

# 5. REEMPLAZO: Publicar tu proyecto API
RUN dotnet publish "GestionVeterinaria.Api.csproj" -c Release -o /app/publish

# 6. Imagen final para correr el programa
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .

# 7. REEMPLAZO: El nombre de tu DLL final
ENTRYPOINT ["dotnet", "GestionVeterinaria.Api.dll"]