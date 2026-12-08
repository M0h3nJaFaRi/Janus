#Requires -Version 7.0
<#
.SYNOPSIS
  Regenerates Postman + Bruno collections (optionally refreshes OpenAPI from a running API).
#>
param(
    [switch]$Fetch,
    [string]$BaseUrl = 'https://localhost:7001'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
$nodeArgs = @((Join-Path $here 'build-collections.mjs'))
if ($Fetch) { $nodeArgs += '--fetch' }

Push-Location $here
try {
    if ($Fetch) {
        $swaggerUrl = ($BaseUrl.TrimEnd('/')) + '/swagger/v1/swagger.json'
        Write-Host "Fetching $swaggerUrl"
        Invoke-WebRequest -Uri $swaggerUrl -OutFile (Join-Path $here 'openapi-v1.json') -UseBasicParsing
    }
    node @nodeArgs
}
finally {
    Pop-Location
}