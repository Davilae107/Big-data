using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using VentasAplication.Interface;
using VentasDomain.Entities.Csv;

namespace VentasAplication.Services
{
    /// <summary>
   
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
        /// clientes del archivo CSV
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

       
    }
}