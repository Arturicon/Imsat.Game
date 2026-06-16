FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
RUN apt-get update -y && apt-get upgrade -y pip && pip install --upgrade pip
WORKDIR /source

COPY *.sln .
COPY nuget.local/. ./nuget.local/
COPY Imsat.Game.DTO/*.csproj ./Imsat.Game.DTO/
COPY Imsat.Game.Server/*.csproj ./Imsat.Game.Server/
# COPY Imsat.Game.WpfPresentation/*.csproj ./Imsat.Game.WpfPresentation/
# COPY Imsat.WordFormat/*.csproj ./Imsat.WordFormat/
COPY TestProject/*.csproj ./TestProject/
COPY nuget.local.restore.config .

RUN ls --recursive /source/nuget.local/

#RUN dotnet nuget add source /source/nuget.local/
# RUN dotnet restore Imsat.WordFormat/Imsat.WordFormat.csproj --configfile /source/nuget.local.restore.config
RUN dotnet restore Imsat.Game.DTO/Imsat.Game.DTO.csproj --configfile /source/nuget.local.restore.config
RUN dotnet restore Imsat.Game.Server/Imsat.Game.Server.csproj --configfile /source/nuget.local.restore.config

# copy everything else and build app
# COPY Imsat.WordFormat/. ./Imsat.WordFormat/
COPY Imsat.Game.DTO/. ./Imsat.Game.DTO/
COPY Imsat.Game.Server/. ./Imsat.Game.Server/


WORKDIR /source/Imsat.Game.Server
RUN dotnet publish -c Release -o /app --no-restore

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "Imsat.Game.Server.dll"]