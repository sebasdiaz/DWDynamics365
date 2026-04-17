using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Api.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddHttpClient("FnO", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
        });
        services.AddHttpClient("Dataverse", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(120);
        });

        services.AddSingleton<IFnoMetadataService, FnoMetadataService>();
        services.AddSingleton<IDataverseMetadataService, DataverseMetadataService>();
        services.AddSingleton<IMappingStorageService, MappingStorageService>();
    })
    .Build();

host.Run();
