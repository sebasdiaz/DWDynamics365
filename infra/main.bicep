targetScope = 'resourceGroup'

@description('Primary location for all resources')
param location string = resourceGroup().location

@description('Name prefix for resources')
param environmentName string

@description('Storage account connection string')
@secure()
param storageConnectionString string = ''

@description('Location for Static Web App (limited region support)')
param swaLocation string = 'eastus2'

var resourceToken = toLower(uniqueString(resourceGroup().id, environmentName))
var tags = {
  'azd-env-name': environmentName
  application: 'dw-dynamics365'
}

module staticWebApp 'modules/static-web-app.bicep' = {
  name: 'static-web-app'
  params: {
    name: 'swa-${resourceToken}'
    location: swaLocation
    tags: tags
  }
}

module storage 'modules/storage.bicep' = {
  name: 'storage'
  params: {
    name: 'st${resourceToken}'
    location: location
    tags: tags
    containerName: 'mappings'
  }
}

output AZURE_STATIC_WEB_APP_NAME string = staticWebApp.outputs.name
output AZURE_STATIC_WEB_APP_DEFAULT_HOSTNAME string = staticWebApp.outputs.defaultHostname
output AZURE_STORAGE_ACCOUNT_NAME string = storage.outputs.name
output AZURE_STORAGE_CONNECTION_STRING string = storage.outputs.connectionString

// azd uses this output to locate the target resource for deployment
output SERVICE_WEB_RESOURCE_ID string = staticWebApp.outputs.id
