using System.Text.Json;
using VentasAplication.Interface;
using VentasDomain.Entities.Api;

namespace VentasAplication.Services
{
    public class CustomerApiService : ICustomerApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public CustomerApiService()
        {
            _httpClient = new HttpClient();
            _apiUrl = "http://localhost:5277/api/Customers";
        }

        public CustomerApiService(HttpClient httpClient, string apiUrl)
        {
            _httpClient = httpClient;
            _apiUrl = apiUrl;
        }

        public async Task<IEnumerable<CustomerApi>> GetAllCustomersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_apiUrl);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var customers = JsonSerializer.Deserialize<List<CustomerApi>>(content, options);
                
                return customers ?? new List<CustomerApi>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return new List<CustomerApi>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return new List<CustomerApi>();
            }
        }
    }
}
