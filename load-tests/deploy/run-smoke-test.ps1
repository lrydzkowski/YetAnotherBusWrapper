#Requires -Version 7.0
[CmdletBinding()]
param([string] $K6Path = 'k6')

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$InformationPreference = 'Continue'

Import-Module (Join-Path $PSScriptRoot 'LoadTests.psm1') -Force

$testFile = Join-Path -Path $PSScriptRoot -ChildPath '..' -AdditionalChildPath 'k6', 'smoke-test.js'
$outputs = Get-DeploymentOutput
& $K6Path run `
    --env "SENDER_API_URL=$($outputs.senderApiUrl)" `
    --env "QUEUE_CONSUMER_API_URL=$($outputs.queueConsumerApiUrl)" `
    --env "TOPIC_CONSUMER_API_URL=$($outputs.topicConsumerApiUrl)" `
    $testFile
if ($LASTEXITCODE -ne 0) {
    throw "The smoke test failed with k6 exit code $LASTEXITCODE."
}
