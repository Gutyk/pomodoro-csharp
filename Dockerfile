# Imagem base com .NET 8
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Copia o csproj e restaura dependências
COPY *.csproj ./
RUN dotnet restore

# Copia o resto do código
COPY . .

# Build
RUN dotnet build -c Release

# Runtime
FROM mcr.microsoft.com/dotnet/runtime:8.0

WORKDIR /app

# Copia o build
COPY --from=build /app/bin/Release/net8.0/ .

# Executa o app
ENTRYPOINT ["dotnet", "pomodoro-csharp.dll"]
