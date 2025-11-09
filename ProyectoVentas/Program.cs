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
            Console.WriteLine("3. Consultar Clientes desde API");
            Console.WriteLine("4. Consultar Productos desde API");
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
            else if (option == "3")
            {
                await ConsultarClientesApi();
            }
            else if (option == "4")
            {
                await ConsultarProductosApi();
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

        static async Task ConsultarClientesApi()
        {
            Console.WriteLine("\n=== Consultar Clientes desde API ===");
            Console.WriteLine();

            var customerApiService = new CustomerApiService();

            try
            {
                Console.WriteLine("Conectando a la API...");
                var customers = await customerApiService.GetAllCustomersAsync();
                var customersList = customers.ToList();

                if (customersList.Count == 0)
                {
                    Console.WriteLine("No se obtuvieron datos de la API o la API no está disponible.");
                    return;
                }

                Console.WriteLine($"Se obtuvieron {customersList.Count} clientes desde la API");
                Console.WriteLine();

                // Mostrar los primeros 10 clientes
                Console.WriteLine("Primeros 10 clientes:");
                foreach (var customer in customersList.Take(10))
                {
                    Console.WriteLine($"  - ID: {customer.ID_Cliente}");
                    Console.WriteLine($"    Codigo: {customer.Codigo_Cliente}");
                    Console.WriteLine($"    Nombre: {customer.Nombre} {customer.Apellido}");
                    Console.WriteLine($"    Email: {customer.Email}");
                    Console.WriteLine($"    Ciudad: {customer.Ciudad}, {customer.Pais}");
                    Console.WriteLine($"    Telefono: {customer.Telefono}");
                    Console.WriteLine($"    Fecha Registro: {customer.Fecha_Registro:dd/MM/yyyy}");
                    Console.WriteLine();
                }

                // Estadísticas
                Console.WriteLine("Estadísticas:");
                Console.WriteLine($"   - Total de clientes: {customersList.Count:N0}");
                Console.WriteLine($"   - Ciudades únicas: {customersList.Select(c => c.Ciudad).Distinct().Count():N0}");
                Console.WriteLine($"   - Países únicos: {customersList.Select(c => c.Pais).Distinct().Count():N0}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"   Detalles: {ex.StackTrace}");
            }
        }

        static async Task ConsultarProductosApi()
        {
            Console.WriteLine("\n=== Consultar Productos desde API ===");
            Console.WriteLine();

            var productApiService = new ProductApiService();

            try
            {
                Console.WriteLine("Conectando a la API...");
                var products = await productApiService.GetAllProductsAsync();
                var productsList = products.ToList();

                if (productsList.Count == 0)
                {
                    Console.WriteLine("No se obtuvieron datos de la API o la API no está disponible.");
                    return;
                }

                Console.WriteLine($"Se obtuvieron {productsList.Count} productos desde la API");
                Console.WriteLine();

                // Mostrar los primeros 10 productos
                Console.WriteLine("Primeros 10 productos:");
                foreach (var product in productsList.Take(10))
                {
                    Console.WriteLine($"  - ID: {product.ID_Producto}");
                    Console.WriteLine($"    Codigo: {product.Codigo_Producto}");
                    Console.WriteLine($"    Nombre: {product.Nombre}");
                    Console.WriteLine($"    Categoria: {product.Categoria} - {product.Subcategoria}");
                    Console.WriteLine($"    Precio Base: ${product.Precio_Base:N2}");
                    Console.WriteLine($"    Stock: {product.Stock_Disponible} {product.Unidad_Medida}");
                    Console.WriteLine($"    Estado: {(product.Estado ? "Activo" : "Inactivo")}");
                    Console.WriteLine($"    Fecha Creacion: {product.Fecha_Creacion:dd/MM/yyyy}");
                    Console.WriteLine();
                }

                // Estadísticas
                Console.WriteLine("Estadísticas:");
                Console.WriteLine($"   - Total de productos: {productsList.Count:N0}");
                Console.WriteLine($"   - Productos activos: {productsList.Count(p => p.Estado):N0}");
                Console.WriteLine($"   - Categorias únicas: {productsList.Select(p => p.Categoria).Distinct().Count():N0}");
                Console.WriteLine($"   - Precio promedio: ${productsList.Average(p => p.Precio_Base):N2}");
                Console.WriteLine($"   - Stock total: {productsList.Sum(p => p.Stock_Disponible):N0} unidades");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"   Detalles: {ex.StackTrace}");
            }
        }
    }
}