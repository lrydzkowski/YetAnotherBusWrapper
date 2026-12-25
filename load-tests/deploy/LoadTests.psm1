Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$script:DeploymentName = 'load-tests'

function Invoke-AzCli {
    [CmdletBinding()]
    [OutputType([string])]
    param([Parameter(Mandatory)] [string[]] $Arguments)

    $output = & az @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Azure CLI command 'az $($Arguments -join ' ')' failed with exit code $LASTEXITCODE."
    }

    return ($output -join [Environment]::NewLine)
}

function Invoke-AzCliJson {
    [CmdletBinding()]
    param([Parameter(Mandatory)] [string[]] $Arguments)

    $json = Invoke-AzCli -Arguments ($Arguments + @('--output', 'json'))
    if ([string]::IsNullOrWhiteSpace($json)) {
        return $null
    }

    return ($json | ConvertFrom-Json)
}

function Get-DeploymentName {
    [CmdletBinding()]
    [OutputType([string])]
    param()

    return $script:DeploymentName
}

function Get-DeploymentOutput {
    [CmdletBinding()]
    param()

    $outputs = Invoke-AzCliJson -Arguments @(
        'deployment', 'sub', 'show',
        '--name', $script:DeploymentName,
        '--query', 'properties.outputs'
    )
    if ($null -eq $outputs) {
        throw "Deployment '$($script:DeploymentName)' has no outputs. Run deploy-infra.ps1 first."
    }

    $values = [ordered]@{}
    foreach ($property in $outputs.PSObject.Properties) {
        $values[$property.Name] = $property.Value.value
    }

    return [pscustomobject]$values
}

Export-ModuleMember -Function Invoke-AzCli, Invoke-AzCliJson, Get-DeploymentName, Get-DeploymentOutput
