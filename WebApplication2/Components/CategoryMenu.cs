using Microsoft.AspNetCore.Mvc;
using WebApplication2.Model;
using System.Linq;

namespace WebApplication2.Components
{
    public class CategoryMenu : ViewComponent
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryMenu(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _categoryRepository.AllCategories
                .OrderBy(c => c.CategoryName)
                .ToList();  // ✅ Force execution of query
            return View(categories);
        }
    }
}
