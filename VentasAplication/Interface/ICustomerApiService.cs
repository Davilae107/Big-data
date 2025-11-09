namespace VentasAplication.Interface
{
    public interface ICustomerApiService : Repositories.ICustomerApiRepository
    {
        // Solo hereda GetAllCustomersAsync de ICustomerApiRepository
    }
}
