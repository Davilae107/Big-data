using System.Text.Json;
using VentasAplication.Interface;
using VentasDomain.Entities.Api;

namespace VentasAplication.Services
{
    public class ProductApiService : IProductApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ProductApiService()
        {
            _httpClient = new HttpClient();
            _apiUrl = "http://localhost:5277/api/Products";
        }

        public ProductApiService(HttpClient httpClient, string apiUrl)
        {
            _httpClient = httpClient;
            _apiUrl = apiUrl;
        }

        public async Task<IEnumerable<ProductApi>> GetAllProductsAsync()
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

                var products = JsonSerializer.Deserialize<List<ProductApi>>(content, options);
                
                return products ?? new List<ProductApi>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return new List<ProductApi>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return new List<ProductApi>();
            }
        }
    }
}
