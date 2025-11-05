using Moq;
using System.Collections.Generic;
using System.Linq;
using WebApplication2.Model;

namespace VardhanPieShopTest.Mocks
{
    public class RepositoryMocks
    {
        public static Mock<IPieRepository> GetPieRepository()
        {
            var pies = new List<Pie>
            {
                new Pie
                {
                    Name = "Strawberry Pie",
                    Price = 15.95M,
                    ShortDescription = "Lorem Ipsum",
                    LongDescription = "Icing carrot cake jelly-o cheesecake...",
                    Category = Categories["Fruit pies"],
                    ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrypie.jpg",
                    InStock = true,
                    IsPieOfTheWeek = false,
                    ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrypiesmall.jpg"
                },
                new Pie
                {
                    Name = "Cheese Cake",
                    Price = 18.95M,
                    ShortDescription = "Lorem Ipsum",
                    LongDescription = "Icing carrot cake jelly-o cheesecake...",
                    Category = Categories["Cheese cakes"],
                    ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cheesecake.jpg",
                    InStock = true,
                    IsPieOfTheWeek = false,
                    ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cheesecakesmall.jpg"
                },
                new Pie
                {
                    Name = "Rhubarb Pie",
                    Price = 15.95M,
                    ShortDescription = "Lorem Ipsum",
                    LongDescription = "Icing carrot cake jelly-o cheesecake...",
                    Category = Categories["Fruit pies"],
                    ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/rhubarbpie.jpg",
                    InStock = true,
                    IsPieOfTheWeek = true,
                    ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/rhubarbpiesmall.jpg"
                },
                new Pie
                {
                    Name = "Pumpkin Pie",
                    Price = 12.95M,
                    ShortDescription = "Lorem Ipsum",
                    LongDescription = "Icing carrot cake jelly-o cheesecake...",
                    Category = Categories["Seasonal pies"],
                    ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/pumpkinpie.jpg",
                    InStock = true,
                    IsPieOfTheWeek = true,
                    ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/pumpkinpiesmall.jpg"
                }
            };

            // Mock Pie Repository
            var mockPieRepository = new Mock<IPieRepository>();
            mockPieRepository.Setup(repo => repo.AllPies).Returns(pies);
            mockPieRepository.Setup(repo => repo.GetPieById(It.IsAny<int>())).Returns(pies[0]);
            return mockPieRepository;
        }

        public static Mock<ICategoryRepository> GetCategoryRepository()
        {
            var categories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Fruit pies", Description = "Fruit based pies" },
                new Category { CategoryId = 2, CategoryName = "Cheese cakes", Description = "Cheese based cakes" },
                new Category { CategoryId = 3, CategoryName = "Seasonal pies", Description = "Available seasonally" }
            };

            var mockCategoryRepository = new Mock<ICategoryRepository>();
            mockCategoryRepository.Setup(repo => repo.AllCategories).Returns(categories);

            return mockCategoryRepository;
        }

        // Static dictionary for category lookup
        private static Dictionary<string, Category> _categories;

        public static Dictionary<string, Category> Categories
        {
            get
            {
                if (_categories == null)
                {
                    var list = new[]
                    {
                        new Category { CategoryName = "Fruit pies" },
                        new Category { CategoryName = "Cheese cakes" },
                        new Category { CategoryName = "Seasonal pies" }
                    };

                    _categories = new Dictionary<string, Category>();
                    foreach (var c in list)
                    {
                        _categories.Add(c.CategoryName, c);
                    }
                }

                return _categories;
            }
        }
    }
}
