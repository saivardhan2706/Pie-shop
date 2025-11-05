using WebApplication2.Model;

namespace WebApplication2.ViewModel
{
    public class HomeViewModel
    {
        public IEnumerable<Pie> PieOfTheWeek { get; set; }

        public HomeViewModel(IEnumerable<Pie> pieOfTheWeek) 
        {
            PieOfTheWeek = pieOfTheWeek;
        }
    }
}
