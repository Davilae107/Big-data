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

            Console.WriteLine("\n✅ Proceso completado.");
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
                Console.WriteLine("📋 Cargando clientes desde CSV...");
                var customers = await customerService.GetAllCustomersAsync();
                var customersList = customers.ToList();

                Console.WriteLine($"✅ Se cargaron {customersList.Count} clientes");
                Console.WriteLine();

                // Mostrar los primeros 5 clientes
                Console.WriteLine("👥 Primeros 5 clientes:");
                foreach (var customer in customersList.Take(5))
                {
                    Console.WriteLine($"  • ID: {customer.CustomerID}");
                    Console.WriteLine($"    Nombre: {customer.FirstName} {customer.LastName}");
                    Console.WriteLine($"    Email: {customer.Email}");
                    Console.WriteLine($"    Ciudad: {customer.City}, {customer.Country}");
                    Console.WriteLine($"    Teléfono: {customer.Phone}");
                    Console.WriteLine();
                }

                // Obtener conteo total
                var count = await customerService.GetCustomersCountAsync();
                Console.WriteLine($"📊 Total de clientes en el sistema: {count:N0}");
                Console.WriteLine();

                // Buscar un cliente por ID
                Console.Write("🔍 Buscar cliente por ID (ingrese ID o presione Enter para saltar): ");
                var searchId = Console.ReadLine();
                
                if (!string.IsNullOrWhiteSpace(searchId))
                {
                    var customer = await customerService.GetCustomerByIdAsync(searchId);
                    if (customer != null)
                    {
                        Console.WriteLine($"\n✅ Cliente encontrado:");
                        Console.WriteLine($"   Nombre: {customer.FirstName} {customer.LastName}");
                        Console.WriteLine($"   Email: {customer.Email}");
                        Console.WriteLine($"   Ciudad: {customer.City}");
                    }
                    else
                    {
                        Console.WriteLine($"\n❌ No se encontró el cliente con ID: {searchId}");
                    }
                }

                // Buscar clientes por nombre
                Console.Write("\n🔍 Buscar clientes por nombre (ingrese nombre o presione Enter para saltar): ");
                var searchName = Console.ReadLine();
                
                if (!string.IsNullOrWhiteSpace(searchName))
                {
                    var foundCustomers = await customerService.SearchCustomersByNameAsync(searchName);
                    var foundList = foundCustomers.ToList();
                    
                    Console.WriteLine($"\n✅ Se encontraron {foundList.Count} clientes:");
                    foreach (var customer in foundList.Take(10))
                    {
                        Console.WriteLine($"   • {customer.FirstName} {customer.LastName} - {customer.Email}");
                    }
                    
                    if (foundList.Count > 10)
                    {
                        Console.WriteLine($"   ... y {foundList.Count - 10} más");
                    }
                }

                // Agrupar clientes por país
                Console.WriteLine("\n🌍 Clientes por país (Top 10):");
                var customersByCountry = customersList
                    .GroupBy(c => c.Country)
                    .OrderByDescending(g => g.Count())
                    .Take(10);

                foreach (var group in customersByCountry)
                {
                    Console.WriteLine($"   • {group.Key}: {group.Count():N0} clientes");
                }

                // Estadísticas adicionales
                Console.WriteLine("\n📈 Estadísticas:");
                var citiesCount = customersList.Select(c => c.City).Distinct().Count();
                var countriesCount = customersList.Select(c => c.Country).Distinct().Count();
                
                Console.WriteLine($"   • Ciudades únicas: {citiesCount:N0}");
                Console.WriteLine($"   • Países únicos: {countriesCount:N0}");
                Console.WriteLine($"   • Clientes con email: {customersList.Count(c => !string.IsNullOrEmpty(c.Email)):N0}");
                Console.WriteLine($"   • Clientes con teléfono: {customersList.Count(c => !string.IsNullOrEmpty(c.Phone)):N0}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error inesperado: {ex.Message}");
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
                Console.WriteLine("🔌 Conectando a la base de datos...");
                await context.Database.CanConnectAsync();
                Console.WriteLine("✅ Conexión exitosa!");
                Console.WriteLine();

                // Obtener todas las ventas
                Console.WriteLine("📋 Cargando ventas desde la base de datos...");
                var sales = await saleService.GetAllSalesAsync();
                var salesList = sales.ToList();

                Console.WriteLine($"✅ Se cargaron {salesList.Count:N0} ventas");
                Console.WriteLine();

                // Mostrar las primeras 10 ventas
                Console.WriteLine("💰 Primeras 10 ventas:");
                foreach (var sale in salesList.Take(10))
                {
                    Console.WriteLine($"  • ID Venta: {sale.IdVenta}");
                    Console.WriteLine($"    Factura: {sale.IdFactura} | Producto: {sale.IdProducto}");
                    Console.WriteLine($"    Cantidad: {sale.Cantidad} | Precio Unit: ${sale.PrecioUnitario:N2}");
                    Console.WriteLine($"    Descuento: ${sale.DescuentoLinea:N2} | Total: ${sale.TotalLinea:N2}");
                    Console.WriteLine($"    Fecha: {sale.FechaVenta:dd/MM/yyyy}");
                    Console.WriteLine();
                }

                // Estadísticas calculadas con LINQ
                Console.WriteLine("� Estadísticas:");
                Console.WriteLine($"   • Total de ventas: {salesList.Count:N0}");
                Console.WriteLine($"   • Monto total: ${salesList.Sum(s => s.TotalLinea):N2}");
                Console.WriteLine($"   • Promedio por venta: ${salesList.Average(s => s.TotalLinea):N2}");
                Console.WriteLine($"   • Venta máxima: ${salesList.Max(s => s.TotalLinea):N2}");
                Console.WriteLine($"   • Venta mínima: ${salesList.Min(s => s.TotalLinea):N2}");
                Console.WriteLine();

                // Top 5 productos más vendidos
                Console.WriteLine("� Top 5 Productos por cantidad vendida:");
                var topProducts = salesList
                    .GroupBy(s => s.IdProducto)
                    .Select(g => new { Producto = g.Key, TotalVendido = g.Sum(s => s.TotalLinea) })
                    .OrderByDescending(x => x.TotalVendido)
                    .Take(5);

                foreach (var product in topProducts)
                {
                    Console.WriteLine($"   • Producto {product.Producto}: ${product.TotalVendido:N2}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"   Detalles: {ex.InnerException?.Message ?? ex.StackTrace}");
            }
        }
    }
}