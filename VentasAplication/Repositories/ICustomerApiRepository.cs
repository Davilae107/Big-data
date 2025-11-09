using VentasDomain.Entities.Api;

namespace VentasAplication.Repositories
{
    public interface ICustomerApiRepository
    {
        Task<IEnumerable<CustomerApi>> GetAllCustomersAsync();
    }
}
