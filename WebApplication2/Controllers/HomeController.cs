using Microsoft.AspNetCore.Mvc;
using WebApplication2.Model;
using WebApplication2.ViewModel;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPieRepository _PieRepository;

        public HomeController(IPieRepository pieRepository)
        {
            _PieRepository = pieRepository;
        }
        public IActionResult Index()
        {
            var piesOfTheWeek = _PieRepository.PieOfTheWeek;
            var homeViewModel = new HomeViewModel(piesOfTheWeek);
            return View(homeViewModel);
        }
    }
}
