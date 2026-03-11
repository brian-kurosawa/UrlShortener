FROM mcr.microsoft.com/dotnet/sdk:9.0 AS base

WORKDIR /App

COPY src .

FROM base AS build

RUN dotnet restore src.sln

FROM build AS publish

RUN dotnet publish main/UrlShortener.Api/UrlShortener.Api.csproj -c Release -r linux-x64 --self-contained false -o ./Publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0-noble-chiseled AS run

WORKDIR /App

COPY --from=publish /App/Publish ./Publish

ENTRYPOINT ["dotnet", "./Publish/UrlShortener.Api.dll"]