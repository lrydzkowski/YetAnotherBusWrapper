targetScope = 'subscription'

@description('Azure region for all resources.')
param location string

@description('Workload prefix used in every resource name. Lowercase letters and digits only.')
@minLength(2)
@maxLength(8)
param prefix string

@description('Environment name used in every resource name. Lowercase letters and digits only.')
@minLength(2)
@maxLength(6)
param environmentName string

@description('SKU of each Linux App Service plan.')
param appServicePlanSku string

@description('Public IPv4 address of the machine allowed to reach the applications.')
@minLength(7)
param clientIpAddress string

resource resourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: 'rg-${prefix}-${environmentName}'
  location: location
}

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring'
  scope: resourceGroup
  params: {
    location: location
    workspaceName: 'log-${prefix}-${environmentName}'
    applicationInsightsName: 'appi-${prefix}-${environmentName}'
  }
}

module serviceBus 'modules/service-bus.bicep' = {
  name: 'service-bus'
  scope: resourceGroup
  params: {
    location: location
    namespaceName: 'sbns-${prefix}-${environmentName}'
    workspaceId: monitoring.outputs.workspaceId
  }
}

module network 'modules/network.bicep' = {
  name: 'network'
  scope: resourceGroup
  params: {
    location: location
    virtualNetworkName: 'vnet-${prefix}-${environmentName}'
    containerSubnetName: 'snet-${prefix}-aci-${environmentName}'
  }
}

module storage 'modules/storage.bicep' = {
  name: 'storage'
  scope: resourceGroup
  params: {
    location: location
    storageAccountName: 'st${prefix}${environmentName}${take(uniqueString(subscription().id, prefix, environmentName), 6)}'
  }
}

module queueConsumerApi 'modules/web-app.bicep' = {
  name: 'queue-consumer-api'
  scope: resourceGroup
  params: {
    location: location
    planName: 'asp-${prefix}-queue-consumer-${environmentName}'
    webAppName: 'app-${prefix}-queue-consumer-${environmentName}'
    planSkuName: appServicePlanSku
    applicationInsightsName: monitoring.outputs.applicationInsightsName
    workspaceId: monitoring.outputs.workspaceId
    serviceBusNamespaceName: serviceBus.outputs.namespaceName
    allowedIpAddress: clientIpAddress
  }
}

module topicConsumerApi 'modules/web-app.bicep' = {
  name: 'topic-consumer-api'
  scope: resourceGroup
  params: {
    location: location
    planName: 'asp-${prefix}-topic-consumer-${environmentName}'
    webAppName: 'app-${prefix}-topic-consumer-${environmentName}'
    planSkuName: appServicePlanSku
    applicationInsightsName: monitoring.outputs.applicationInsightsName
    workspaceId: monitoring.outputs.workspaceId
    serviceBusNamespaceName: serviceBus.outputs.namespaceName
    allowedIpAddress: clientIpAddress
  }
}

module senderApi 'modules/web-app.bicep' = {
  name: 'sender-api'
  scope: resourceGroup
  params: {
    location: location
    planName: 'asp-${prefix}-sender-${environmentName}'
    webAppName: 'app-${prefix}-sender-${environmentName}'
    planSkuName: appServicePlanSku
    applicationInsightsName: monitoring.outputs.applicationInsightsName
    workspaceId: monitoring.outputs.workspaceId
    serviceBusNamespaceName: serviceBus.outputs.namespaceName
    allowedIpAddress: clientIpAddress
    allowedSubnetIds: [
      network.outputs.containerSubnetId
    ]
  }
}

output resourceGroupName string = resourceGroup.name
output senderApiName string = senderApi.outputs.webAppName
output senderApiUrl string = senderApi.outputs.url
output queueConsumerApiName string = queueConsumerApi.outputs.webAppName
output queueConsumerApiUrl string = queueConsumerApi.outputs.url
output topicConsumerApiName string = topicConsumerApi.outputs.webAppName
output topicConsumerApiUrl string = topicConsumerApi.outputs.url
output storageAccountName string = storage.outputs.storageAccountName
output fileShareName string = storage.outputs.fileShareName
output containerSubnetId string = network.outputs.containerSubnetId
output containerGroupName string = 'ci-${prefix}-k6-${environmentName}'
