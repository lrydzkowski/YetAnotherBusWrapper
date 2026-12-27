@description('Name of the container group that runs k6.')
param containerGroupName string

@description('Name of the run, which is also its directory on the file share.')
param runName string

@description('URL of the Sender API.')
param senderApiUrl string

@description('Resource ID of the subnet delegated to Azure Container Instances.')
param containerSubnetId string

@description('Name of the storage account that holds the k6 scripts and results.')
param storageAccountName string

@description('Name of the file share that holds the k6 scripts and results.')
param fileShareName string

var mountPath = '/mnt/k6'
var runPath = '${mountPath}/${runName}'

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-05-01' existing = {
  name: storageAccountName
}

resource containerGroup 'Microsoft.ContainerInstance/containerGroups@2023-05-01' = {
  name: containerGroupName
  location: resourceGroup().location
  tags: {
    runName: runName
  }
  properties: {
    osType: 'Linux'
    restartPolicy: 'Never'
    subnetIds: [
      {
        id: containerSubnetId
      }
    ]
    containers: [
      {
        name: 'k6'
        properties: {
          image: 'grafana/k6:2.4.0'
          command: [
            'k6'
            'run'
            '--quiet'
            '--summary-export'
            '${runPath}/summary.json'
            '${runPath}/performance-test.js'
          ]
          resources: {
            requests: {
              cpu: 2
              memoryInGB: 4
            }
          }
          environmentVariables: [
            {
              name: 'SENDER_API_URL'
              value: senderApiUrl
            }
            {
              name: 'K6_WEB_DASHBOARD'
              value: 'true'
            }
            {
              name: 'K6_WEB_DASHBOARD_EXPORT'
              value: '${runPath}/dashboard.html'
            }
          ]
          volumeMounts: [
            {
              name: 'k6-runs'
              mountPath: mountPath
            }
          ]
        }
      }
    ]
    volumes: [
      {
        name: 'k6-runs'
        azureFile: {
          shareName: fileShareName
          storageAccountName: storageAccount.name
          storageAccountKey: storageAccount.listKeys().keys[0].value
        }
      }
    ]
  }
}
