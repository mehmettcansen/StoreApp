using StoreApp.Entities.Models;

namespace StoreApp.Services.Contracts
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAllCategories(bool trackChanges);
        
    }
}
