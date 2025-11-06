public interface IinventoryRepositories
{
    Task<IEnumerable<InventoryItem>> GetAllItemsAsync();
}