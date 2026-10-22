using Microsoft.EntityFrameworkCore;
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
            // Reject blank names
            ArgumentException.ThrowIfNullOrWhiteSpace(pokemonName, nameof(pokemonName));

            // Reject duplicate names (case-insensitive)
            if (_context.Pokemons.Any(p => p.Name.ToLower() == pokemonName.Trim().ToLower()))
            {
                throw new InvalidOperationException($"A Pokémon with the name '{pokemonName}' already exists.");
            }

            // Adds a Pokemon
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

        public List<Pokemon> ListPokemonWithTypes()
        {
            // Returns data that can be printed like:
            //      Pikachu: Electric
            //      Gyarados: Water, Flying
            // Must use Include() to load related data
            return _context.Pokemons
                .Include(p => p.Types)
                .OrderBy(p => p.Name)
                .ToList();
        }
    }
}
