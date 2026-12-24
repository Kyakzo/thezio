FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Thezio.sln ./
COPY src/Thezio.Domain/Thezio.Domain.csproj src/Thezio.Domain/
COPY src/Thezio.Application/Thezio.Application.csproj src/Thezio.Application/
COPY src/Thezio.Infrastructure/Thezio.Infrastructure.csproj src/Thezio.Infrastructure/
COPY src/Thezio.Web/Thezio.Web.csproj src/Thezio.Web/
RUN dotnet restore src/Thezio.Web/Thezio.Web.csproj

COPY src/ src/
RUN dotnet publish src/Thezio.Web/Thezio.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .

USER $APP_UID
ENTRYPOINT ["dotnet", "Thezio.Web.dll"]