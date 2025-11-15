using Fall2025_Project3_epage1.Models;

namespace Fall2025_Project3_epage1.ViewModels
{
    public class actDetailsVM
    {
        public Actors Acts { get; set; }
        public List<Movies> Movs { get; set; }
        public List<string> ActTwts { get; set; }
        public List<double> ActSents { get; set; }
        public double AvgSent { get; set; }

    }
}