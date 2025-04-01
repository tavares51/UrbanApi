# Usando a imagem base do runtime do ASP.NET
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Etapa de build da aplicação
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copia apenas o arquivo de projeto e restaura as dependências
COPY UrbanApi/UrbanApi.csproj UrbanApi/
WORKDIR /src/UrbanApi
RUN dotnet restore "UrbanApi.csproj"

# Copia todo o código-fonte para dentro do container
COPY . .

# Compila a aplicação
RUN dotnet build "UrbanApi.csproj" -c Release -o /app/build

# Publicação da aplicação
FROM build AS publish
RUN dotnet publish "UrbanApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Imagem final para execução da aplicação
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Definir URLs para execução no Docker
ENV ASPNETCORE_URLS=http://+:80

# Comando de entrada para execução da API
ENTRYPOINT ["dotnet", "UrbanApi.dll"]
