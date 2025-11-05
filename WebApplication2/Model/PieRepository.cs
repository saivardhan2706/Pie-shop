using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication2.Model
{
    public class PieRepository : IPieRepository
    {
        private readonly VardhanPieShopDbContext _vardhanPieShopDbContext;

        public PieRepository(VardhanPieShopDbContext vardhanPieShopDbContext)
        {
            _vardhanPieShopDbContext = vardhanPieShopDbContext;
        }

        public IEnumerable<Pie> AllPies
        {
            get
            {
                return _vardhanPieShopDbContext.pies.Include(c => c.Category);
            }
        }

        public IEnumerable<Pie> PieOfTheWeek
        {
            get
            {
                return _vardhanPieShopDbContext.pies
                    .Include(c => c.Category)
                    .Where(p => p.IsPieOfTheWeek);
            }
        }

        public Pie? GetPieById(int pieId)
        {
            return _vardhanPieShopDbContext.pies
                .Include(p => p.Category)
                .FirstOrDefault(p => p.PieId == pieId);
        }

        public IEnumerable<Pie> SearchPies(string searchQuery)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
                return Enumerable.Empty<Pie>();

            return _vardhanPieShopDbContext.pies
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(searchQuery) ||
                            p.ShortDescription.Contains(searchQuery) ||
                            p.LongDescription.Contains(searchQuery))
                .ToList();
        }
    }
}
