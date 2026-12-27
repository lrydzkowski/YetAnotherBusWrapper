#Requires -Version 7.0
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$InformationPreference = 'Continue'

Import-Module (Join-Path $PSScriptRoot 'LoadTests.psm1') -Force

$script:LoadTestsDirectory = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$script:HealthTimeoutSeconds = 600
$script:HealthPollSeconds = 10

function Build-WebAppPackage {
    [OutputType([string])]
    param([Parameter(Mandatory)] [string] $ProjectName)

    $projectFile = Join-Path -Path $script:LoadTestsDirectory -ChildPath 'src' -AdditionalChildPath $ProjectName, "$ProjectName.csproj"
    $artifactsDirectory = Join-Path $script:LoadTestsDirectory 'artifacts'
    $publishDirectory = Join-Path $artifactsDirectory $ProjectName
    $packageFile = Join-Path $artifactsDirectory "$ProjectName.zip"
    foreach ($path in @($publishDirectory, $packageFile)) {
        if (Test-Path -LiteralPath $path) {
            Remove-Item -LiteralPath $path -Recurse -Force
        }
    }

    & dotnet publish $projectFile --configuration Release --output $publishDirectory | Out-Host
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish of $ProjectName failed with exit code $LASTEXITCODE."
    }

    [System.IO.Compression.ZipFile]::CreateFromDirectory($publishDirectory, $packageFile)

    return $packageFile
}

function Wait-WebAppReady {
    param([Parameter(Mandatory)] [string] $Url)

    $readinessUrl = "$Url/health/ready"
    $deadline = [DateTimeOffset]::UtcNow.AddSeconds($script:HealthTimeoutSeconds)
    while ([DateTimeOffset]::UtcNow -lt $deadline) {
        $status = Get-ReadinessStatus -Url $readinessUrl
        Write-Information "$($readinessUrl): $status"
        if ($status -eq '200') {
            return
        }

        Start-Sleep -Seconds $script:HealthPollSeconds
    }

    throw "$readinessUrl did not return 200 within $($script:HealthTimeoutSeconds) s."
}

function Get-ReadinessStatus {
    [OutputType([string])]
    param([Parameter(Mandatory)] [string] $Url)

    try {
        return [string][int](Invoke-WebRequest -Uri $Url -TimeoutSec 30 -SkipHttpErrorCheck).StatusCode
    }
    catch [System.Net.Http.HttpRequestException], [System.Threading.Tasks.TaskCanceledException] {
        return $_.Exception.Message
    }
}

function Publish-WebApp {
    param(
        [Parameter(Mandatory)] [string] $ResourceGroupName,
        [Parameter(Mandatory)] [string] $ProjectName,
        [Parameter(Mandatory)] [string] $WebAppName,
        [Parameter(Mandatory)] [string] $Url
    )

    Write-Information "Deploying $ProjectName to $WebAppName"
    $packageFile = Build-WebAppPackage -ProjectName $ProjectName
    Invoke-AzCli -Arguments @(
        'webapp', 'deploy',
        '--resource-group', $ResourceGroupName,
        '--name', $WebAppName,
        '--src-path', $packageFile,
        '--type', 'zip',
        '--output', 'none'
    ) | Out-Null
    Wait-WebAppReady -Url $Url
}

$outputs = Get-DeploymentOutput
Publish-WebApp -ResourceGroupName $outputs.resourceGroupName -ProjectName 'YetAnotherBusWrapper.LoadTests.QueueConsumerApi' `
    -WebAppName $outputs.queueConsumerApiName -Url $outputs.queueConsumerApiUrl
Publish-WebApp -ResourceGroupName $outputs.resourceGroupName -ProjectName 'YetAnotherBusWrapper.LoadTests.TopicConsumerApi' `
    -WebAppName $outputs.topicConsumerApiName -Url $outputs.topicConsumerApiUrl
Publish-WebApp -ResourceGroupName $outputs.resourceGroupName -ProjectName 'YetAnotherBusWrapper.LoadTests.SenderApi' `
    -WebAppName $outputs.senderApiName -Url $outputs.senderApiUrl
