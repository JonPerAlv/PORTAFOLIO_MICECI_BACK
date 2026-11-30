# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY MIG.sln ./
COPY MIG.API/MIG.API.csproj MIG.API/
COPY MIG.BLL/MIG.BLL.csproj MIG.BLL/
COPY MIG.DAL/MIG.DAL.csproj MIG.DAL/
COPY MIG.DTO/MIG.DTO.csproj MIG.DTO/
COPY MIG.IOC/MIG.IOC.csproj MIG.IOC/
COPY MIG.Model/MIG.Model.csproj MIG.Model/
COPY MIG.Utility/MIG.Utility.csproj MIG.Utility/

RUN dotnet restore MIG.API/MIG.API.csproj

COPY . .
RUN dotnet publish MIG.API/MIG.API.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MIG.API.dll"]
