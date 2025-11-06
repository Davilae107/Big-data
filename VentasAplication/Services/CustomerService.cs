using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using VentasAplication.Interface;
using VentasDomain.Entities.Csv;

namespace VentasAplication.Services
{
    /// <summary>
    /// Servicio para gestionar operaciones con clientes desde archivos CSV
    /// </summary>
    public class CustomerService : ICustomerService
    {
        private readonly string _csvFilePath;
        private List<Customer>? _cachedCustomers;

        public CustomerService()
        {
            _csvFilePath = @"C:\Users\Emilio\Desktop\itla\7mo cuatri\csv ventas\customers.csv";
        }

        public CustomerService(string csvFilePath)
        {
            _csvFilePath = csvFilePath;
        }

        /// <summary>
        /// Obtiene todos los clientes del archivo CSV
        /// </summary>
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            if (_cachedCustomers != null)
            {
                return _cachedCustomers;
            }

            return await Task.Run(() =>
            {
                if (!File.Exists(_csvFilePath))
                {
                    throw new FileNotFoundException($"El archivo CSV no se encontró en la ruta: {_csvFilePath}");
                }

                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    BadDataFound = null
                };

                using var reader = new StreamReader(_csvFilePath);
                using var csv = new CsvReader(reader, config);

                _cachedCustomers = csv.GetRecords<Customer>().ToList();
                return _cachedCustomers;
            });
        }

        /// <summary>
        /// Obtiene un cliente por su ID
        /// </summary>
        public async Task<Customer?> GetCustomerByIdAsync(string customerId)
        {
            var customers = await GetAllCustomersAsync();
            return customers.FirstOrDefault(c => c.CustomerID == customerId);
        }

        /// <summary>
        /// Obtiene el conteo total de clientes
        /// </summary>
        public async Task<int> GetCustomersCountAsync()
        {
            var customers = await GetAllCustomersAsync();
            return customers.Count();
        }

        /// <summary>
        /// Busca clientes por nombre (FirstName o LastName)
        /// </summary>
        public async Task<IEnumerable<Customer>> SearchCustomersByNameAsync(string name)
        {
            var customers = await GetAllCustomersAsync();
            return customers.Where(c =>
                c.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase) ||
                c.LastName.Contains(name, StringComparison.OrdinalIgnoreCase)
            );
        }

        /// <summary>
        /// Obtiene clientes filtrados por ciudad
        /// </summary>
        public async Task<IEnumerable<Customer>> GetCustomersByCityAsync(string city)
        {
            var customers = await GetAllCustomersAsync();
            return customers.Where(c =>
                c.City.Equals(city, StringComparison.OrdinalIgnoreCase)
            );
        }

        /// <summary>
        /// Limpia el caché de clientes (útil si el archivo cambia)
        /// </summary>
        public void ClearCache()
        {
            _cachedCustomers = null;
        }
    }
}