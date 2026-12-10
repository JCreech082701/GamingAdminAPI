namespace GamingAdminAPI.DTOs
{
    // ESRB rating (E, E10+, T, M)
    public class GamerRating
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
    }
}
