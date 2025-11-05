using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication2.Model
{
    public static class DbInitializer
    {
        private static Dictionary<string, Category>? categories;

        public static Dictionary<string, Category> Categories
        {
            get
            {
                if (categories == null)
                {
                    var categoryList = new Category[]
                    {
                        new Category { CategoryName = "Fruit pies" },
                        new Category { CategoryName = "Cheese cakes" },
                        new Category { CategoryName = "Seasonal pies" }
                    };

                    categories = new Dictionary<string, Category>();

                    foreach (var category in categoryList)
                    {
                        categories.Add(category.CategoryName, category);
                    }
                }
                return categories;
            }
        }

        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetRequiredService<VardhanPieShopDbContext>();

                // Ensure database is created
                context.Database.EnsureCreated();

                // Seed Categories
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(Categories.Select(c => c.Value));
                }

                // Seed Pies
                if (!context.pies.Any())
                {
                    context.pies.AddRange(
                        new Pie
                        {
                            Name = "Apple Pie",
                            Price = 12.95M,
                            ShortDescription = "Our famous apple pies!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Fruit pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/applepie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/applepiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = true,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Blueberry Cheese Cake",
                            Price = 18.95M,
                            ShortDescription = "You'll love it!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Cheese cakes"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/blueberrycheesecake.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/blueberrycheesecakesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Cheese Cake",
                            Price = 18.95M,
                            ShortDescription = "Plain cheese cake. Plain pleasure.",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Cheese cakes"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cheesecake.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cheesecakesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Cherry Pie",
                            Price = 15.95M,
                            ShortDescription = "A summer classic!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Fruit pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cherrypie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cherrypiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Christmas Apple Pie",
                            Price = 13.95M,
                            ShortDescription = "Happy holidays with this pie!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Seasonal pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/christmasapplepie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/christmasapplepiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Cranberry Pie",
                            Price = 17.95M,
                            ShortDescription = "A Christmas favorite",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Seasonal pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cranberrypie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/cranberrypiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Peach Pie",
                            Price = 15.95M,
                            ShortDescription = "Sweet as peach",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Fruit pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/peachpie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/peachpiesmall.jpg",
                            InStock = false,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Pumpkin Pie",
                            Price = 12.95M,
                            ShortDescription = "Our Halloween favorite",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Seasonal pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/pumpkinpie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/pumpkinpiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = true,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Rhubarb Pie",
                            Price = 15.95M,
                            ShortDescription = "My God, so sweet!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Fruit pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/rhubarbpie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/rhubarbpiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = true,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Strawberry Pie",
                            Price = 15.95M,
                            ShortDescription = "Our delicious strawberry pie!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Fruit pies"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrypie.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrypiesmall.jpg",
                            InStock = true,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        },
                        new Pie
                        {
                            Name = "Strawberry Cheese Cake",
                            Price = 18.95M,
                            ShortDescription = "You'll love it!",
                            LongDescription = "Icing carrot cake jelly-o cheesecake...",
                            Category = Categories["Cheese cakes"],
                            ImageUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrycheesecake.jpg",
                            ImageThumbnailUrl = "https://gillcleerenpluralsight.blob.core.windows.net/files/strawberrycheesecakesmall.jpg",
                            InStock = false,
                            IsPieOfTheWeek = false,
                            AllergyInformation = ""
                        }
                    );
                }

                context.SaveChanges();
            }
        }
    }
}
