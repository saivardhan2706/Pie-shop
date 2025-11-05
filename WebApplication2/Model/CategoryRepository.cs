
namespace WebApplication2.Model
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly VardhanPieShopDbContext _vardhanPieShopDbContext;
        public CategoryRepository(VardhanPieShopDbContext vardhanPieShopDbContext) 
        {
            this._vardhanPieShopDbContext = vardhanPieShopDbContext;
        }

        public IEnumerable<Category> AllCategories =>
            _vardhanPieShopDbContext.Categories.OrderBy(p => p.CategoryName);
        
    }
}
