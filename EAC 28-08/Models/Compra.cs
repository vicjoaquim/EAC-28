namespace LojaDeGames.Models
{
    public class Compra
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime Data { get; set; }
        public decimal Total { get; set; }
        public List<int> JogosIds { get; set; } = new();
    }
}
