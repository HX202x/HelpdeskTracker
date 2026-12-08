FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY helpdesk-tracker.csproj ./
RUN dotnet restore helpdesk-tracker.csproj
COPY . .
RUN dotnet publish helpdesk-tracker.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish ./
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
USER $APP_UID
ENTRYPOINT ["dotnet", "helpdesk-tracker.dll"]
