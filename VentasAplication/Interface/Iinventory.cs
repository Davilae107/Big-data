public interface IInventoryService : IinventoryRepositories
{
    Task<IEnumerable<InventoryItem>> GetAllItemsAsync();
}