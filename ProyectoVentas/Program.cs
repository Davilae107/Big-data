using Microsoft.EntityFrameworkCore;
using VentasAplication.Data;
using VentasAplication.Services;

namespace ProyectoVentas
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Gestión de Clientes y Ventas ===");
            Console.WriteLine();

            // Seleccionar opción
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("1. Gestión de Clientes (CSV)");
            Console.WriteLine("2. Gestión de Ventas (SQL Server)");
            Console.Write("\nOpción: ");
            var option = Console.ReadLine();

            if (option == "1")
            {
                await GestionClientes();
            }
            else if (option == "2")
            {
                await GestionVentas();
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }

            Console.WriteLine("\nProceso completado.");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        static async Task GestionClientes()
        {
            Console.WriteLine("\n=== Gestión de Clientes ===");
            Console.WriteLine();

            var customerService = new CustomerService();

            try
            {
                // Obtener todos los clientes
                Console.WriteLine("Cargando clientes desde CSV...");
                var customers = await customerService.GetAllCustomersAsync();
                var customersList = customers.ToList();

                Console.WriteLine($"Se cargaron {customersList.Count} clientes");
                Console.WriteLine();

                // Mostrar estadísticas
                Console.WriteLine("Estadísticas:");
                Console.WriteLine($"   - Total de clientes: {customersList.Count:N0}");
                Console.WriteLine($"   - Ciudades únicas: {customersList.Select(c => c.City).Distinct().Count():N0}");
                Console.WriteLine($"   - Países únicos: {customersList.Select(c => c.Country).Distinct().Count():N0}");
                Console.WriteLine();
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                Console.WriteLine($"   Detalles: {ex.StackTrace}");
            }
        }

        static async Task GestionVentas()
        {
            Console.WriteLine("\n=== Gestión de Ventas (SQL Server) ===");
            Console.WriteLine();

            // Configurar DbContext con connection string
            var optionsBuilder = new DbContextOptionsBuilder<SalesDbContext>();
            optionsBuilder.UseSqlServer("Server=DAVILA;Database=SalesAnalysisDB;Trusted_Connection=true;TrustServerCertificate=true;");

            using var context = new SalesDbContext(optionsBuilder.Options);
            var saleService = new SaleService(context);

            try
            {
                // Probar conexión
                Console.WriteLine("Conectando a la base de datos...");
                await context.Database.CanConnectAsync();
                Console.WriteLine("Conexión exitosa!");
                Console.WriteLine();

                // Obtener todas las ventas
                Console.WriteLine("Cargando ventas desde la base de datos...");
                var sales = await saleService.GetAllSalesAsync();
                var salesList = sales.ToList();

                Console.WriteLine($"Se cargaron {salesList.Count:N0} ventas");
                Console.WriteLine();

                // Mostrar estadísticas
                Console.WriteLine("Estadísticas:");
                Console.WriteLine($"   - Total de ventas: {salesList.Count:N0}");
                Console.WriteLine($"   - Monto total: ${salesList.Sum(s => s.TotalLinea):N2}");
                Console.WriteLine($"   - Promedio por venta: ${salesList.Average(s => s.TotalLinea):N2}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"   Detalles: {ex.InnerException?.Message ?? ex.StackTrace}");
            }
        }
    }
}