using 'main.bicep'

param location = 'polandcentral'
param prefix = 'yabw3'
param environmentName = 'perf'
param appServicePlanSku = 'P0v3'
param clientIpAddress = readEnvironmentVariable('CLIENT_IP_ADDRESS')
