namespace WebApplication2.Model
{
    public interface IPieRepository
    {
        IEnumerable<Pie> AllPies {  get; }
        IEnumerable<Pie> PieOfTheWeek { get; }

        Pie? GetPieById(int PieId);

        IEnumerable<Pie> SearchPies(string searchQuery);
    }
}
