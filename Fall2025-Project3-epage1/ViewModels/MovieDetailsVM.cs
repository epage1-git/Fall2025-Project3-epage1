using Fall2025_Project3_epage1.Models;

namespace Fall2025_Project3_epage1.ViewModels
{
    public class MovieDetailsVM
    {
        public Movies Mov { get; set; }
        public List<Actors> Act { get; set; }
        public List<string> MovReviews { get; set; }
        public List<double> MovSents {  get; set; }
        public double AvgSent {  get; set; }

    }
}
