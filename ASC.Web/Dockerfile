# Sử dụng base image .NET
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Build project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ASC.Web/ASC.Web.csproj", "ASC.Web/"]
COPY ["ASC.Business/ASC.Business.csproj", "ASC.Business/"]
COPY ["ASC.DataAccess/ASC.DataAccess.csproj", "ASC.DataAccess/"]
COPY ["ASC.Model/ASC.Model.csproj", "ASC.Model/"]
COPY ["ASC.Utilities/ASC.Utilities.csproj", "ASC.Utilities/"]

RUN dotnet restore "ASC.Web/ASC.Web.csproj"
COPY . .
WORKDIR "/src/ASC.Web"
RUN dotnet build "ASC.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ASC.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ASC.Web.dll"]