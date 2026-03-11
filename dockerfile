FROM mcr.microsoft.com/dotnet/sdk:9.0

WORKDIR /App

COPY src .

RUN dotnet restore src.sln

RUN dotnet publish main/UrlShortener.Api/UrlShortener.Api.csproj -c Release -r linux-x64 --self-contained false -o ./publish

ENTRYPOINT ["dotnet", "publish/UrlShortener.Api.dll"]