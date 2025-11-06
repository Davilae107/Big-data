using VentasDomain.Entities.Csv;

namespace VentasAplication.Interface
{
    public interface ICustomerService : Repositories.ICustomerRepository
    {
        Task<IEnumerable<Customer>> SearchCustomersByNameAsync(string name);
        Task<IEnumerable<Customer>> GetCustomersByCityAsync(string city);
    }
}