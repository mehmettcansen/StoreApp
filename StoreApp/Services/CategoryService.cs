using StoreApp.Entities.Models;
using StoreApp.Repositories;
using StoreApp.Repositories.Contracts;
using StoreApp.Services.Contracts;

namespace StoreApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepositoryManager _manager;

        public CategoryService(IRepositoryManager manager)
        {
            _manager = manager;
        }

        public IEnumerable<Category> GetAllCategories(bool trackChanges)
        {
            return _manager.Category.FindAll(trackChanges);
        }

      
    }
}
