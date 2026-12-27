#Requires -Version 7.0
[CmdletBinding()]
param([switch] $Force)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$InformationPreference = 'Continue'

Import-Module (Join-Path $PSScriptRoot 'LoadTests.psm1') -Force

function Confirm-Deletion {
    [OutputType([bool])]
    param([Parameter(Mandatory)] [string] $ResourceGroupName)

    Invoke-AzCli -Arguments @('resource', 'list', '--resource-group', $ResourceGroupName, '--output', 'table') | Out-Host
    $answer = Read-Host -Prompt "Type $ResourceGroupName to delete it and everything in it"

    return $answer.Trim() -eq $ResourceGroupName
}

$resourceGroupName = (Get-DeploymentOutput).resourceGroupName
if (-not $Force -and -not (Confirm-Deletion -ResourceGroupName $resourceGroupName)) {
    Write-Information 'Cancelled.'
    return
}

Write-Information "Deleting resource group $resourceGroupName"
Invoke-AzCli -Arguments @('group', 'delete', '--name', $resourceGroupName, '--yes', '--output', 'none') | Out-Null
Invoke-AzCli -Arguments @('deployment', 'sub', 'delete', '--name', (Get-DeploymentName)) | Out-Null
