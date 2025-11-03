namespace BlazorPokeApi.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public Sprites Sprites { get; set; }
    }

    public class Sprites
    {
        public Other Other { get; set; }
    }

    public class Other
    {
        public OfficialArtwork Official_Artwork { get; set; }
    }

    public class OfficialArtwork
    {
        public string Front_Default { get; set; }
    }
}
