using Fall2025_Project3_epage1.Models;

namespace Fall2025_Project3_epage1.ViewModels
{
    public class MovActDetailsVM
    {
        public int Id { get; set; }
        public int MovID { get; set; }
        public int ActID { get; set; }

        public List<Movies> Movies { get; set; } = new();
        public List<Actors> Actors { get; set; } = new();
        public List<MovAct> Relations { get; set; } = new();
    }
}