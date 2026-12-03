namespace PujcovnaVideoherApi.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int MinAge { get; set; }
        public int TotalCopies { get; set; }
        public int CategoryId { get; set; }
    }
}
