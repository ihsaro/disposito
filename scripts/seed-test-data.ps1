# Adds test users and events, by running seed-test-data.sql in the database of compose.yaml.
# The application has to be running, with at least one account. For development only:
#   powershell -ExecutionPolicy Bypass -File scripts/seed-test-data.ps1

$ErrorActionPreference = 'Stop'

Get-Content "$PSScriptRoot/seed-test-data.sql" |
    docker compose -f "$PSScriptRoot/../compose.yaml" exec -T database `
        psql -U postgres -d disposito

# Without this, PowerShell reports a success even when the command above failed.
exit $LASTEXITCODE
