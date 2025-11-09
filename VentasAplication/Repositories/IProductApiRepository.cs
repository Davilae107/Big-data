using VentasDomain.Entities.Api;

namespace VentasAplication.Repositories
{
    public interface IProductApiRepository
    {
        Task<IEnumerable<ProductApi>> GetAllProductsAsync();
    }
}
