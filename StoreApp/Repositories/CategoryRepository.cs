using StoreApp.Entities.Models;
using StoreApp.Repositories.Contracts;

namespace StoreApp.Repositories
{
    public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(RepositoryContext context) : base(context)
        {
        }
    }
    
    
}
