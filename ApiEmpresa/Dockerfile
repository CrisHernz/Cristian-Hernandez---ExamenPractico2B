FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8087

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ApiEmpresa.csproj", "."]
RUN dotnet restore "ApiEmpresa.csproj"
COPY . .
RUN dotnet build "ApiEmpresa.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ApiEmpresa.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8087
ENTRYPOINT ["dotnet", "ApiEmpresa.dll"]
