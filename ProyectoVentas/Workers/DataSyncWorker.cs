using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using VentasAplication.Services;
using VentasAplication.Data;

namespace ProyectoVentas.Workers
{
    public class DataSyncWorker : BackgroundService
    {
        private readonly ILogger<DataSyncWorker> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(30);

        public DataSyncWorker(ILogger<DataSyncWorker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Iniciando DataSyncWorker...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await SincronizarDatos(stoppingToken);
                    await Task.Delay(_interval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("DataSyncWorker fue cancelado.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error en DataSyncWorker: {ex.Message}");
                    await Task.Delay(_interval, stoppingToken);
                }
            }
        }

        private async Task SincronizarDatos(CancellationToken stoppingToken)
        {
            _logger.LogInformation("--- Iniciando sincronización de datos ---");
            _logger.LogInformation("Hora: {Timestamp}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            _logger.LogInformation("");

            // Opcion 1: Sincronizar Clientes desde CSV
            await SincronizarClientesCSV();

            _logger.LogInformation("");

            // Opcion 2: Sincronizar Ventas desde SQL Server
            await SincronizarVentasSqlServer();

            _logger.LogInformation("");

            // Opcion 3: Sincronizar Clientes desde API
            await SincronizarClientesAPI();

            _logger.LogInformation("");

            // Opcion 4: Sincronizar Productos desde API
            await SincronizarProductosAPI();

            _logger.LogInformation("--- Sincronización completada ---");
            _logger.LogInformation("");
        }

        private async Task SincronizarClientesCSV()
        {
            try
            {
                _logger.LogInformation("Sincronizando Clientes desde CSV...");
                var customerService = new CustomerService();
                var customers = await customerService.GetAllCustomersAsync();
                var customersList = customers.ToList();

                _logger.LogInformation("Se cargaron {Count} clientes desde CSV", customersList.Count);
                _logger.LogInformation("- Ciudades únicas: {CiudadesCount}", customersList.Select(c => c.City).Distinct().Count());
                _logger.LogInformation("- Países únicos: {PaisesCount}", customersList.Select(c => c.Country).Distinct().Count());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al sincronizar clientes desde CSV: {Message}", ex.Message);
            }
        }

        private async Task SincronizarVentasSqlServer()
        {
            try
            {
                _logger.LogInformation("Sincronizando Ventas desde SQL Server...");
                
                var optionsBuilder = new DbContextOptionsBuilder<SalesDbContext>();
                optionsBuilder.UseSqlServer("Server=DAVILA;Database=SalesAnalysisDB;Trusted_Connection=true;TrustServerCertificate=true;");

                using var context = new SalesDbContext(optionsBuilder.Options);
                
                if (!await context.Database.CanConnectAsync())
                {
                    _logger.LogWarning("No se pudo conectar a la base de datos SQL Server");
                    return;
                }

                var saleService = new SaleService(context);
                var sales = await saleService.GetAllSalesAsync();
                var salesList = sales.ToList();

                _logger.LogInformation("Se cargaron {Count} ventas desde SQL Server", salesList.Count);
                _logger.LogInformation("- Monto total: ${MontoTotal:N2}", salesList.Sum(s => s.TotalLinea));
                _logger.LogInformation("- Promedio por venta: ${Promedio:N2}", salesList.Average(s => s.TotalLinea));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al sincronizar ventas: {Message}", ex.Message);
            }
        }

        private async Task SincronizarClientesAPI()
        {
            try
            {
                _logger.LogInformation("Sincronizando Clientes desde API...");
                var customerApiService = new CustomerApiService();
                var customers = await customerApiService.GetAllCustomersAsync();
                var customersList = customers.ToList();

                if (customersList.Count == 0)
                {
                    _logger.LogWarning("No se obtuvieron clientes desde la API");
                    return;
                }

                _logger.LogInformation("Se obtuvieron {Count} clientes desde API", customersList.Count);
                _logger.LogInformation("- Ciudades únicas: {CiudadesCount}", customersList.Select(c => c.Ciudad).Distinct().Count());
                _logger.LogInformation("- Países únicos: {PaisesCount}", customersList.Select(c => c.Pais).Distinct().Count());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al sincronizar clientes desde API: {Message}", ex.Message);
            }
        }

        private async Task SincronizarProductosAPI()
        {
            try
            {
                _logger.LogInformation("Sincronizando Productos desde API...");
                var productApiService = new ProductApiService();
                var products = await productApiService.GetAllProductsAsync();
                var productsList = products.ToList();

                if (productsList.Count == 0)
                {
                    _logger.LogWarning("No se obtuvieron productos desde la API");
                    return;
                }

                _logger.LogInformation("Se obtuvieron {Count} productos desde API", productsList.Count);
                _logger.LogInformation("- Productos activos: {ActiveCount}", productsList.Count(p => p.Estado));
                _logger.LogInformation("- Categorías únicas: {CategoriesCount}", productsList.Select(p => p.Categoria).Distinct().Count());
                _logger.LogInformation("- Precio promedio: ${Promedio:N2}", productsList.Average(p => p.Precio_Base));
                _logger.LogInformation("- Stock total: {StockTotal:N0} unidades", productsList.Sum(p => p.Stock_Disponible));
            }
            catch (Exception ex)
            {
                _logger.LogError("Error al sincronizar productos desde API: {Message}", ex.Message);
            }
        }
    }
}
