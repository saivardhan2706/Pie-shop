using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VardhanPieShopTest.Mocks;
using WebApplication2.Controllers;
using WebApplication2.ViewModel;

namespace VardhanPieShopTest.Controllers
{
    public class PieControllerTest
    {
        [Fact]
        public void List_EmptyCategory_ReturnsAllPies()
        {
            // arrange
            var mockPieRepository = RepositoryMocks.GetPieRepository();
            var mockCategoryRepository = RepositoryMocks.GetCategoryRepository();

            var pieController = new PieController(mockPieRepository.Object, mockCategoryRepository.Object);

            //act
            var result = pieController.List("");

            //assert

            var viewResult = Assert.IsType<ViewResult>(result);
            var pieListViewModel = Assert.IsAssignableFrom<PieListViewModel>(viewResult.ViewData.Model);
            Assert.Equal(4,pieListViewModel.Pies.Count());
        }
    }
}
