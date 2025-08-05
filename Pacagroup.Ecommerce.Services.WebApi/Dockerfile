FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /scr
COPY . .
WORKDIR /scr/Pacagroup.Ecommerce.Services.WebApi
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build-env /scr/Pacagroup.Ecommerce.Services.WebApi/out ./

ENTRYPOINT ["dotnet", "Pacagroup.Ecommerce.Services.WebApi.dll"]