FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.sln .
COPY qlNoteApp/*.csproj qlNoteApp/
RUN dotnet restore

COPY . .
WORKDIR /src/qlNoteApp
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "qlNoteApp.dll"]