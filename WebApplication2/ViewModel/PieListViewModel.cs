using WebApplication2.Model;

namespace WebApplication2.ViewModel
{
    public class PieListViewModel
    {
        // Properties used in the view
        public IEnumerable<Pie> Pies { get; set; }
        public string CurrentCategory { get; set; }

        // Constructor to initialize properties
        public PieListViewModel(IEnumerable<Pie> pies, string currentCategory)
        {
            Pies = pies;
            CurrentCategory = currentCategory;
        }
    }
}
