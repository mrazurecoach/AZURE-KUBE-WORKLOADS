# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["RajuTrainingInstitute.csproj", "./"]
RUN dotnet restore "RajuTrainingInstitute.csproj"
COPY . .
RUN dotnet publish "RajuTrainingInstitute.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN mkdir -p /app/data
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RajuTrainingInstitute.dll"]
