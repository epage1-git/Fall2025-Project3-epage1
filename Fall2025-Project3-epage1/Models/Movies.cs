
namespace Fall2025_Project3_epage1.Models
{
    public class Movies
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string IMDBlink { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        public byte[]? Poster { get; set; }
        public ICollection<MovAct> MovActors { get; set; } = new List<MovAct>();
    }
}
