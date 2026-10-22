
namespace PokemonPractice.Data.Models
{
    public class Pokemon
    {
        // Primary key for the Pokemon entity.
        public int Id { get; set; }
        // Start with an empty string rather than a null name.
        public string Name { get; set; } = string.Empty;


        override public string ToString()
        {
            return $"Pokemon {{ Id = {Id}, Name = {Name} }}";
        }

    }
}
