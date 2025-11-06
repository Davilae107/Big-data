using VentasAplication.Services;

namespace ProyectoVentas
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Gestión de Clientes ===");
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

            Console.WriteLine("\n✅ Proceso completado.");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}