#Requires -Version 7.0
<#
.SYNOPSIS
  Regenerates Postman collection from the running Janus API OpenAPI document.
.PARAMETER BaseUrl
  API base URL (default http://localhost:5001).
#>
param(
    [string]$BaseUrl = 'http://localhost:5001'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
$openApiPath = Join-Path $here 'openapi-v1.json'
$collectionPath = Join-Path $here 'Janus.postman_collection.json'

$swaggerUrl = ($BaseUrl.TrimEnd('/')) + '/swagger/v1/swagger.json'
Write-Host "Fetching $swaggerUrl"
Invoke-WebRequest -Uri $swaggerUrl -OutFile $openApiPath -UseBasicParsing

Push-Location $here
try {
    npx --yes openapi-to-postmanv2 -s openapi-v1.json -o Janus.postman_collection.json -p -O folderStrategy=Tags
}
finally {
    Pop-Location
}

# Restore Janus-local defaults (converter sets baseUrl to "/")
$json = Get-Content -Raw -LiteralPath $collectionPath | ConvertFrom-Json
$json.variable = @(
    @{ key = 'baseUrl'; value = $BaseUrl },
    @{ key = 'devUserId'; value = '1' },
    @{ key = 'ledgerId'; value = '00000000-0000-0000-0000-000000000000' }
)
if ($json.auth.apikey) {
    $val = $json.auth.apikey | Where-Object { $_.key -eq 'value' } | Select-Object -First 1
    if ($val) { $val.value = '{{devUserId}}' }
}
$json | ConvertTo-Json -Depth 100 | Set-Content -LiteralPath $collectionPath -Encoding utf8
Write-Host "Updated $collectionPath"