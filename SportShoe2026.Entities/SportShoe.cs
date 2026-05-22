namespace SportShoe2026.Entities
{
    public class SportShoe
    {
        public int ShoeId { get; set; }
        public string Model { get; set; } = null!;
        public decimal Price { get; set; }
        public bool Active { get; set; }
        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;
        public int SIZeId { get; set; }
        public SIZe SIZe { get; set; } = null!;
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public int SportId { get; set; }
        public Sport Sport { get; set; } =null!;
        public string Description { get; set; } = null!;
    }
}
