FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RentFlow.Api.csproj", "."]
RUN dotnet restore "RentFlow.Api.csproj"

COPY . .
RUN dotnet build "RentFlow.Api.csproj" -c Release -o /app/build --no-restore
RUN dotnet publish "RentFlow.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RentFlow.Api.dll"]
