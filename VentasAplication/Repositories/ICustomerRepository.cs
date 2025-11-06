using VentasDomain.Entities.Csv;

namespace VentasAplication.Repositories
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        
    }
}