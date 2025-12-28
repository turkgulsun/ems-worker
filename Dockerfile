FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/EmsWorker.Worker/EmsWorker.Worker.csproj", "src/EmsWorker.Worker/"]
COPY ["src/EmsWorker.Application/EmsWorker.Application.csproj", "src/EmsWorker.Application/"]
COPY ["src/EmsWorker.Domain/EmsWorker.Domain.csproj", "src/EmsWorker.Domain/"]
COPY ["src/EmsWorker.Infrastructure/EmsWorker.Infrastructure.csproj", "src/EmsWorker.Infrastructure/"]
RUN dotnet restore "src/EmsWorker.Worker/EmsWorker.Worker.csproj"
COPY . .
WORKDIR "/src/src/EmsWorker.Worker"
RUN dotnet build "EmsWorker.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/src/EmsWorker.Worker"
RUN dotnet publish "EmsWorker.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EmsWorker.Worker.dll"]
