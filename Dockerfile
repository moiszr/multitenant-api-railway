FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Solution/*.slnx ./Solution/
COPY Solution/Api/Api.csproj Solution/Api/
COPY Solution/Application/Application.csproj Solution/Application/
COPY Solution/Domain/Domain.csproj Solution/Domain/
COPY Solution/Infrastructure/Infrastructure.csproj Solution/Infrastructure/
COPY Solution/Tests/Tests.csproj Solution/Tests/
RUN dotnet restore Solution/ACT06.slnx

COPY Solution/ ./Solution/
WORKDIR /src/Solution
RUN dotnet publish Api/Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

ENTRYPOINT ["sh", "-c", "dotnet Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
