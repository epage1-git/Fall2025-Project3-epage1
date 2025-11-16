namespace Fall2025_Project3_epage1.Models
{
    public class Actors
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string IMDBlink { get; set; }
        public byte[]? Photo { get; set; }
        public ICollection<MovAct> MovActors { get; set; } = new List<MovAct>();
    }
}
