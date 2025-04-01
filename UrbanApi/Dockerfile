# Usando a imagem base do runtime do ASP.NET
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copia apenas o arquivo de projeto para restaurar dependências
COPY UrbanApi/UrbanApi.csproj UrbanApi/

# Define a pasta correta antes da restauração
WORKDIR /src/UrbanApi
RUN dotnet restore

# Copia todo o código-fonte para dentro do container
COPY UrbanApi/. ./UrbanApi/

# Define a pasta correta e compila a aplicação
WORKDIR /src/UrbanApi
RUN dotnet build -c Release -o /app/build

# Publicação da aplicação
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Imagem final para execução da API
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Definir URLs para execução no Docker
ENV ASPNETCORE_URLS=http://+:80

# Comando de entrada para execução da API
ENTRYPOINT ["dotnet", "UrbanApi.dll"]
