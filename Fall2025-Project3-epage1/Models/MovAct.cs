namespace Fall2025_Project3_epage1.Models
{
    public class MovAct
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movies Mov { get; set; }
        public int ActorId {  get; set; }
        public Actors Act { get; set; }
    }
}
