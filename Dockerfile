FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY . .
RUN dotnet publish --source https://api.nuget.org/v3/index.json --source https://nuget.twenty57.com/linx8/api/v3/index.json --verbosity minimal --output publish TestApp

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
COPY --from=build publish ./
ENTRYPOINT ["dotnet", "TestApp.dll"]
