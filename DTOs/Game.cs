namespace GamingAdminAPI.DTOs
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Achievements { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int GenreId { get; set; }
        public int GamerRatingId { get; set; }
        public int ReviewCount { get; set; }

        public Genre Genre { get; set; } = null!;

        public GamerRating GamerRating { get; set; } = null!;

        public List<Review> Reviews { get; set; } = null!;
    }
}
