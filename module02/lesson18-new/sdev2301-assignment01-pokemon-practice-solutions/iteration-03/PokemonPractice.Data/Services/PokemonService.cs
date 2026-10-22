using PokemonPractice.Data.Data;
using PokemonPractice.Data.Models;

namespace PokemonPractice.Data.Services
{
    public class PokemonService
    {
        private readonly AppDbContext _context;
        public PokemonService(AppDbContext context)
        {
            _context = context;
        }

        public Pokemon AddPokemon(string pokemonName)
        {
            // Adds a Pokémon
            var pokemon = new Pokemon
            {
                Name = pokemonName.Trim()
            };
            _context.Pokemons.Add(pokemon);
            _context.SaveChanges();
            return pokemon;
        }

        public List<Pokemon> ListPokemons()
        {
            return _context.Pokemons
                .OrderBy(p => p.Name)
                .ToList();
        }
    }
}
