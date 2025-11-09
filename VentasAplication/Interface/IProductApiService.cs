namespace VentasAplication.Interface
{
    public interface IProductApiService : Repositories.IProductApiRepository
    {
        // Solo hereda GetAllProductsAsync de IProductApiRepository
    }
}
