# Dùng image .NET SDK để build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy file .csproj và restore
COPY *.sln .
COPY DemoApp/*.csproj DemoApp/
RUN dotnet restore

# Copy toàn bộ code và build
COPY . .
WORKDIR /src/DemoApp
RUN dotnet publish -c Release -o /app

# Runtime image nhẹ hơn
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "DemoApp.dll"]
