FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["complyai-ai-service.csproj", "./"]
RUN dotnet restore "complyai-ai-service.csproj"

COPY . .
RUN dotnet publish "complyai-ai-service.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "complyai-ai-service.dll"]
