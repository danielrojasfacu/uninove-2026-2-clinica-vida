FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ClinicaVida.Web/*.csproj ClinicaVida.Web/
RUN dotnet restore ClinicaVida.Web/ClinicaVida.Web.csproj
COPY . .
RUN dotnet publish ClinicaVida.Web/ClinicaVida.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ClinicaVida.Web.dll"]
