FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY WNC_M-u.sln ./
COPY src/SacThaoMoc.Core/SacThaoMoc.Core.csproj src/SacThaoMoc.Core/
COPY src/SacThaoMoc.Data/SacThaoMoc.Data.csproj src/SacThaoMoc.Data/
COPY src/SacThaoMoc.Web/SacThaoMoc.Web.csproj src/SacThaoMoc.Web/
RUN dotnet restore src/SacThaoMoc.Web/SacThaoMoc.Web.csproj
COPY src/ src/
RUN dotnet publish src/SacThaoMoc.Web/SacThaoMoc.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SacThaoMoc.Web.dll"]
