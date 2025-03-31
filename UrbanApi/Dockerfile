# 1️⃣ Imagem base para rodar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# 2️⃣ Imagem do SDK para compilar a aplicação
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copia somente o arquivo .csproj para restaurar as dependências
COPY UrbanApi/*.csproj UrbanApi/

# Restaura os pacotes primeiro (melhor cache)
RUN dotnet restore "UrbanApi/UrbanApi.csproj"

# Agora copia todo o código
COPY . .

WORKDIR "/src/UrbanApi"
RUN dotnet build -c Release -o /app/build

# 3️⃣ Publicação da aplicação
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# 4️⃣ Configuração final da imagem
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UrbanApi.dll"]
