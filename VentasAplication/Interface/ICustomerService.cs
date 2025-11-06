using VentasDomain.Entities.Csv;

namespace VentasAplication.Interface
{
    public interface ICustomerService : Repositories.ICustomerRepository
    {
        // Solo hereda GetAllCustomersAsync de ICustomerRepository
    }
}