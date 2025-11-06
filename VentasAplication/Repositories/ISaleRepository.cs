using VentasDomain.Entities.Database;

namespace VentasAplication.Repositories
{
    public interface ISaleRepository
    {
        Task<IEnumerable<Sale>> GetAllSalesAsync();
    }
}