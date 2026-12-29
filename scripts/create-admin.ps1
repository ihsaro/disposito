# Makes an admin from an existing account, by running create-admin.sql in the database of compose.yaml.
# The application has to be running. Sign up on the website and confirm the email first, then:
#   powershell -ExecutionPolicy Bypass -File scripts/create-admin.ps1 admin@example.com

param(
    [Parameter(Mandatory)]
    [string] $EmailAddress
)

$ErrorActionPreference = 'Stop'

Get-Content "$PSScriptRoot/create-admin.sql" |
    docker compose -f "$PSScriptRoot/../compose.yaml" exec -T database `
        psql -U postgres -d disposito -v "email=$EmailAddress"

# Without this, PowerShell reports a success even when the command above failed.
exit $LASTEXITCODE
