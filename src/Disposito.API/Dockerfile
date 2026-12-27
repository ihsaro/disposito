# Built from the root of the repository, which holds Directory.Packages.props:
# docker build -f src/Disposito.API/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

# Restored before the code is copied, so packages are only downloaded again when a project file changes.
COPY Directory.Packages.props .
COPY src/Disposito.API/Disposito.API.csproj src/Disposito.API/
COPY src/Disposito.Application/Disposito.Application.csproj src/Disposito.Application/
COPY src/Disposito.Domain/Disposito.Domain.csproj src/Disposito.Domain/
COPY src/Disposito.Infrastructure/Disposito.Infrastructure.csproj src/Disposito.Infrastructure/
COPY src/Disposito.SharedKernel/Disposito.SharedKernel.csproj src/Disposito.SharedKernel/
RUN dotnet restore src/Disposito.API/Disposito.API.csproj

COPY src/Disposito.API/ src/Disposito.API/
COPY src/Disposito.Application/ src/Disposito.Application/
COPY src/Disposito.Domain/ src/Disposito.Domain/
COPY src/Disposito.Infrastructure/ src/Disposito.Infrastructure/
COPY src/Disposito.SharedKernel/ src/Disposito.SharedKernel/
RUN dotnet publish src/Disposito.API/Disposito.API.csproj --configuration Release --no-restore --output /publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /publish .

# Non-root user of the base image, which listens on 8080 by default.
USER $APP_UID
# Made by that user, for the volume mounted there to belong to it as well instead of to root.
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys
EXPOSE 8080
ENTRYPOINT ["dotnet", "Disposito.API.dll"]
