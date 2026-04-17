<#
.SYNOPSIS
    Deploy DW Dynamics 365 to Azure Static Web Apps
.DESCRIPTION
    Builds both Client and API projects, then deploys using SWA CLI.
    Requires: azd provisioned, SWA deployment token.
.PARAMETER DeploymentToken
    The SWA deployment token. If not provided, retrieves it via az CLI.
#>
param(
    [string]$DeploymentToken
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot

Write-Host "=== Building Client ===" -ForegroundColor Cyan
dotnet publish "$root\src\Client\Client.csproj" -c Release -o "$root\deploy\client"

Write-Host "=== Building API ===" -ForegroundColor Cyan
dotnet publish "$root\src\Api\Api.csproj" -c Release -o "$root\deploy\api"

# Get deployment token if not provided
if (-not $DeploymentToken) {
    Write-Host "=== Getting SWA deployment token ===" -ForegroundColor Cyan
    $swaName = azd env get-value AZURE_STATIC_WEB_APP_NAME 2>$null
    if (-not $swaName) {
        Write-Host "ERROR: Run 'azd provision' first, or provide -DeploymentToken" -ForegroundColor Red
        exit 1
    }
    $rgName = azd env get-value AZURE_RESOURCE_GROUP 2>$null
    if (-not $rgName) {
        $envName = azd env get-value AZURE_ENV_NAME
        $location = azd env get-value AZURE_LOCATION
        $rgName = "rg-$envName"
    }
    $DeploymentToken = az staticwebapp secrets list --name $swaName --resource-group $rgName --query "properties.apiKey" -o tsv
}

Write-Host "=== Deploying to Static Web App ===" -ForegroundColor Cyan
npx @azure/static-web-apps-cli deploy `
    "$root\deploy\client\wwwroot" `
    --api-location "$root\deploy\api" `
    --deployment-token $DeploymentToken

Write-Host "=== Deployment complete ===" -ForegroundColor Green
