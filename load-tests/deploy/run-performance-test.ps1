#Requires -Version 7.0
[CmdletBinding()]
param([switch] $Resume)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$InformationPreference = 'Continue'

Import-Module (Join-Path $PSScriptRoot 'LoadTests.psm1') -Force

$script:K6Directory = (Resolve-Path -LiteralPath (Join-Path -Path $PSScriptRoot -ChildPath '..' -AdditionalChildPath 'k6')).Path
$script:ResultsDirectory = Join-Path $script:K6Directory 'results'
$script:RunTemplateFile = Join-Path -Path $PSScriptRoot -ChildPath '..' -AdditionalChildPath 'infra', 'k6-run.bicep'
$script:TimeoutMinutes = 90
$script:PollSeconds = 30
$script:MaxStatusFailures = 5

function Start-PerformanceTest {
    [OutputType([string])]
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    Assert-NoContainerGroup -Outputs $Outputs
    $runName = "performance-test-$([DateTimeOffset]::Now.ToString('yyyyMMdd-HHmmss'))"
    Publish-K6File -Outputs $Outputs -RunName $runName
    Save-HeapReport -Outputs $Outputs -RunName $runName -Stage 'before'
    New-K6ContainerGroup -Outputs $Outputs -RunName $runName

    return $runName
}

function Assert-NoContainerGroup {
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    $names = @(Invoke-AzCliJson -Arguments @(
            'container', 'list',
            '--resource-group', $Outputs.resourceGroupName,
            '--query', '[].name'
        ))
    if ($names -contains $Outputs.containerGroupName) {
        throw ("Container group $($Outputs.containerGroupName) already exists. Collect that run with -Resume, or delete it with " +
            "'az container delete --resource-group $($Outputs.resourceGroupName) --name $($Outputs.containerGroupName) --yes'.")
    }
}

function Publish-K6File {
    param(
        [Parameter(Mandatory)] [pscustomobject] $Outputs,
        [Parameter(Mandatory)] [string] $RunName
    )

    Write-Information "Uploading the k6 files to $($Outputs.fileShareName)/$RunName"
    Invoke-AzCli -Arguments @(
        'storage', 'file', 'upload-batch',
        '--account-name', $Outputs.storageAccountName,
        '--destination', $Outputs.fileShareName,
        '--destination-path', $RunName,
        '--source', $script:K6Directory,
        '--pattern', '*.js',
        '--output', 'none'
    ) | Out-Null
}

function Save-HeapReport {
    param(
        [Parameter(Mandatory)] [pscustomobject] $Outputs,
        [Parameter(Mandatory)] [string] $RunName,
        [Parameter(Mandatory)] [ValidateSet('before', 'after')] [string] $Stage
    )

    Write-Information "Forcing a garbage collection in each application ($Stage the test)"
    $report = [ordered]@{
        senderApi = Invoke-GarbageCollection -Url $Outputs.senderApiUrl
        queueConsumerApi = Invoke-GarbageCollection -Url $Outputs.queueConsumerApiUrl
        topicConsumerApi = Invoke-GarbageCollection -Url $Outputs.topicConsumerApiUrl
    }
    New-Item -ItemType Directory -Path $script:ResultsDirectory -Force | Out-Null
    $report | ConvertTo-Json -Depth 5 |
        Set-Content -LiteralPath (Join-Path $script:ResultsDirectory "$RunName-gc-$Stage.json")
}

function Invoke-GarbageCollection {
    param([Parameter(Mandatory)] [string] $Url)

    return Invoke-RestMethod -Method Post -Uri "$Url/diagnostics/gc" -TimeoutSec 60
}

function New-K6ContainerGroup {
    param(
        [Parameter(Mandatory)] [pscustomobject] $Outputs,
        [Parameter(Mandatory)] [string] $RunName
    )

    Write-Information "Starting $RunName in container group $($Outputs.containerGroupName)"
    Invoke-AzCli -Arguments @(
        'deployment', 'group', 'create',
        '--name', 'k6-run',
        '--resource-group', $Outputs.resourceGroupName,
        '--template-file', $script:RunTemplateFile,
        '--parameters',
        "containerGroupName=$($Outputs.containerGroupName)",
        "runName=$RunName",
        "senderApiUrl=$($Outputs.senderApiUrl)",
        "containerSubnetId=$($Outputs.containerSubnetId)",
        "storageAccountName=$($Outputs.storageAccountName)",
        "fileShareName=$($Outputs.fileShareName)",
        '--output', 'none'
    ) | Out-Null
}

function Get-CurrentRunName {
    [OutputType([string])]
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    $runName = Invoke-AzCli -Arguments @(
        'container', 'show',
        '--resource-group', $Outputs.resourceGroupName,
        '--name', $Outputs.containerGroupName,
        '--query', 'tags.runName',
        '--output', 'tsv'
    )
    if ([string]::IsNullOrWhiteSpace($runName)) {
        throw "Container group $($Outputs.containerGroupName) has no runName tag."
    }

    return $runName.Trim()
}

function Wait-PerformanceTest {
    [OutputType([int])]
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    Write-Information "Waiting for k6 to finish. If this script stops, the test continues; collect it with -Resume."
    $deadline = [DateTimeOffset]::UtcNow.AddMinutes($script:TimeoutMinutes)
    $statusFailures = 0
    while ([DateTimeOffset]::UtcNow -lt $deadline) {
        try {
            $state = Get-ContainerState -Outputs $Outputs
            $statusFailures = 0
        }
        catch {
            $statusFailures++
            if ($statusFailures -ge $script:MaxStatusFailures) {
                throw
            }

            Write-Warning "Reading the container state failed: $($_.Exception.Message)"
            Start-Sleep -Seconds $script:PollSeconds
            continue
        }

        if ($null -ne $state -and $state.state -eq 'Terminated') {
            return [int]$state.exitCode
        }

        Start-Sleep -Seconds $script:PollSeconds
    }

    throw "k6 did not finish within $($script:TimeoutMinutes) minutes."
}

function Get-ContainerState {
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    return Invoke-AzCliJson -Arguments @(
        'container', 'show',
        '--resource-group', $Outputs.resourceGroupName,
        '--name', $Outputs.containerGroupName,
        '--query', 'containers[0].instanceView.currentState'
    )
}

function Save-K6Result {
    param(
        [Parameter(Mandatory)] [pscustomobject] $Outputs,
        [Parameter(Mandatory)] [string] $RunName
    )

    New-Item -ItemType Directory -Path $script:ResultsDirectory -Force | Out-Null
    $log = Invoke-AzCli -Arguments @(
        'container', 'logs',
        '--resource-group', $Outputs.resourceGroupName,
        '--name', $Outputs.containerGroupName
    )
    $log | Set-Content -LiteralPath (Join-Path $script:ResultsDirectory "$RunName.log")
    Write-Information $log

    foreach ($fileName in @('summary.json', 'dashboard.html')) {
        try {
            Invoke-AzCli -Arguments @(
                'storage', 'file', 'download',
                '--account-name', $Outputs.storageAccountName,
                '--share-name', $Outputs.fileShareName,
                '--path', "$RunName/$fileName",
                '--dest', (Join-Path $script:ResultsDirectory "$RunName-$fileName"),
                '--output', 'none'
            ) | Out-Null
        }
        catch {
            Write-Warning "Downloading $fileName failed: $($_.Exception.Message)"
        }
    }
}

function Remove-K6ContainerGroup {
    param([Parameter(Mandatory)] [pscustomobject] $Outputs)

    Invoke-AzCli -Arguments @(
        'container', 'delete',
        '--resource-group', $Outputs.resourceGroupName,
        '--name', $Outputs.containerGroupName,
        '--yes',
        '--output', 'none'
    ) | Out-Null
}

$outputs = Get-DeploymentOutput
$runName = $Resume ? (Get-CurrentRunName -Outputs $outputs) : (Start-PerformanceTest -Outputs $outputs)
$exitCode = Wait-PerformanceTest -Outputs $outputs
Save-HeapReport -Outputs $outputs -RunName $runName -Stage 'after'
Save-K6Result -Outputs $outputs -RunName $runName
Remove-K6ContainerGroup -Outputs $outputs

Write-Information "Results: $(Join-Path $script:ResultsDirectory $runName)*"
if ($exitCode -ne 0) {
    throw "The performance test failed with k6 exit code $exitCode (99 means a threshold was crossed)."
}
