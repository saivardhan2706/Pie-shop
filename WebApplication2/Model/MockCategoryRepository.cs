namespace WebApplication2.Model
{
    public class MockCategoryRepository:ICategoryRepository
    {
        public IEnumerable<Category> AllCategories =>
            new List<Category>
            {
                new Category{CategoryId =1,CategoryName="Fruit pies", Description="All" +
                    "fruity pies"},
                new Category{CategoryId=2, CategoryName="Chesse Cake", Description="cheesy" +
                    "all the way"},
                new Category{CategoryId=3, CategoryName="Seasonal Pies", Description="get in" +
                    "the mood for a seasonal pies"}
            };
    }
}
