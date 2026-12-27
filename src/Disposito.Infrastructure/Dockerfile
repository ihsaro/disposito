# Creates the tables of the database or updates them, then stops.
#
# Built from the root of the repository, which holds Directory.Packages.props and dotnet-tools.json:
# docker build -f src/Disposito.Infrastructure/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

# Restored before the code is copied, so packages are only downloaded again when a project file changes.
COPY Directory.Packages.props dotnet-tools.json ./
COPY src/Disposito.Application/Disposito.Application.csproj src/Disposito.Application/
COPY src/Disposito.Domain/Disposito.Domain.csproj src/Disposito.Domain/
COPY src/Disposito.Infrastructure/Disposito.Infrastructure.csproj src/Disposito.Infrastructure/
COPY src/Disposito.SharedKernel/Disposito.SharedKernel.csproj src/Disposito.SharedKernel/
RUN dotnet tool restore && dotnet restore src/Disposito.Infrastructure/Disposito.Infrastructure.csproj

COPY src/Disposito.Application/ src/Disposito.Application/
COPY src/Disposito.Domain/ src/Disposito.Domain/
COPY src/Disposito.Infrastructure/ src/Disposito.Infrastructure/
COPY src/Disposito.SharedKernel/ src/Disposito.SharedKernel/
# A program of its own holding every migration, for the image not to need the SDK or the code.
RUN dotnet ef migrations bundle --project src/Disposito.Infrastructure --configuration Release --output /publish/migrations

# Holds ASP.NET Core too, which the project needs for the accounts.
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /publish .

# Non-root user of the base image.
USER $APP_UID
ENTRYPOINT ["./migrations"]
