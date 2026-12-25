#Requires -Version 7.0
[CmdletBinding()]
param(
    [ipaddress] $ClientIpAddress,

    [string] $MetadataLocation = 'polandcentral'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$InformationPreference = 'Continue'

Import-Module (Join-Path $PSScriptRoot 'LoadTests.psm1') -Force

function Resolve-ClientIpAddress {
    [OutputType([string])]
    param([ipaddress] $ClientIpAddress)

    if ($null -eq $ClientIpAddress) {
        $ClientIpAddress = [ipaddress](Invoke-RestMethod -Uri 'https://api.ipify.org' -TimeoutSec 30).ToString().Trim()
    }

    if ($ClientIpAddress.AddressFamily -ne [System.Net.Sockets.AddressFamily]::InterNetwork) {
        throw "Client IP address '$ClientIpAddress' is not an IPv4 address."
    }

    return $ClientIpAddress.ToString()
}

$parameterFile = Join-Path -Path $PSScriptRoot -ChildPath '..' -AdditionalChildPath 'infra', 'main.bicepparam'
$previousClientIpAddress = $env:CLIENT_IP_ADDRESS
try {
    $env:CLIENT_IP_ADDRESS = Resolve-ClientIpAddress -ClientIpAddress $ClientIpAddress
    Write-Information "Deploying the infrastructure. Client IP address: $env:CLIENT_IP_ADDRESS"
    Invoke-AzCli -Arguments @(
        'deployment', 'sub', 'create',
        '--name', (Get-DeploymentName),
        '--location', $MetadataLocation,
        '--parameters', $parameterFile,
        '--output', 'none'
    ) | Out-Null
}
finally {
    $env:CLIENT_IP_ADDRESS = $previousClientIpAddress
}

Write-Information (Get-DeploymentOutput | Format-List | Out-String)
