using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonPractice.Data.Models
{
    public class PokeType
    {
        // Primary key for the PokeType entity.
        public int Id { get; set; }
        // Start with an empty string rather than a null name.
        public string Name { get; set; } = string.Empty;

        // Navigation property to represent the many-to-many relationship with Pokemon.
        public List<Pokemon> Pokemons { get; set; } = new();

        override public string ToString()
        {
            return $"PokeType {{ Id = {Id}, Name = {Name} }}";
        }
    }
}
