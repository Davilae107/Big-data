using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProyectoVentas.Workers;

namespace ProyectoVentas
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices(services =>
                {
                    services.AddHostedService<DataSyncWorker>();
                })
                .Build();

            await host.RunAsync();
        }
    }
}
