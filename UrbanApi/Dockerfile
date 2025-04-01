# Imagem base para a execução do app
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copia apenas o arquivo de projeto
COPY UrbanApi/UrbanApi.csproj UrbanApi/

# Define a pasta de trabalho correta antes da restauração
WORKDIR /src/UrbanApi
RUN dotnet restore "UrbanApi.csproj"

# Copia todo o código-fonte após restaurar as dependências
COPY . .

# Compila a aplicação
RUN dotnet build "UrbanApi.csproj" -c Release -o /app/build

# Publicação da aplicação
FROM build AS publish
RUN dotnet publish "UrbanApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Imagem final para execução do app
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Configuração da URL do ASP.NET Core
ENV ASPNETCORE_URLS=http://+:80

# Inicia a aplicação
ENTRYPOINT ["dotnet", "UrbanApi.dll"]
