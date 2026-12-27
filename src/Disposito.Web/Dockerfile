# Built from the root of the repository, which holds Directory.Packages.props:
# docker build -f src/Disposito.Web/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

# Restored before the code is copied, so packages are only downloaded again when a project file changes.
COPY Directory.Packages.props .
COPY src/Disposito.SharedKernel/Disposito.SharedKernel.csproj src/Disposito.SharedKernel/
COPY src/Disposito.Web/Disposito.Web.csproj src/Disposito.Web/
# The SDK only restores the package holding blazor.web.js when it finds .razor files, which are not copied yet.
RUN dotnet restore src/Disposito.Web/Disposito.Web.csproj -p:RequiresAspNetWebAssets=true

COPY src/Disposito.SharedKernel/ src/Disposito.SharedKernel/
COPY src/Disposito.Web/ src/Disposito.Web/
RUN dotnet publish src/Disposito.Web/Disposito.Web.csproj --configuration Release --no-restore --output /publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /publish .

# Non-root user of the base image, which listens on 8080 by default.
USER $APP_UID
# Made by that user, for the volume mounted there to belong to it as well instead of to root.
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys
EXPOSE 8080
ENTRYPOINT ["dotnet", "Disposito.Web.dll"]
