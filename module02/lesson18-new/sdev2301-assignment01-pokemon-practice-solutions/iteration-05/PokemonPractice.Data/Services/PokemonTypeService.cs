using PokemonPractice.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace PokemonPractice.Data.Services
{
    public class PokemonTypeService
    {
        private readonly AppDbContext _context;
        public PokemonTypeService(AppDbContext context)
        {
            _context = context;
        }

        public void LinkTypeToPokemon(int pokemonId, int typeId)
        {
            // Include loads the saved Types together with the selected Pokemon.
            var pokemon = _context.Pokemons
                .Include(p => p.Types)
                .FirstOrDefault(p => p.Id == pokemonId)
                ?? throw new KeyNotFoundException($"Pokemon with ID {pokemonId} was not found.");

            var poketype = _context.PokeTypes.Find(typeId)
                ?? throw new KeyNotFoundException($"PokeType with ID {typeId} was not found.");

            // Must prevent duplicate links (cannot link the same Type twice)
            if (pokemon.Types.Any(t => t.Id == typeId))
            {
                throw new InvalidOperationException($"This Pokemon is already linked to that Type.");
            }

            // Links a Pokemon to a Type
            pokemon.Types.Add(poketype);
            _context.SaveChanges();
        }

        public void UnlinkTypeFromPokemon(int pokemonId, int typeId)
        {
            // Include loads the saved Types together with the selected Pokemon.
            var pokemon = _context.Pokemons
                .Include(p => p.Types)
                .FirstOrDefault(p => p.Id == pokemonId)
                ?? throw new KeyNotFoundException($"Pokemon with ID {pokemonId} was not found.");

            var poketype = _context.PokeTypes.Find(typeId)
                ?? throw new KeyNotFoundException($"PokeType with ID {typeId} was not found.");

            if (!pokemon.Types.Any(t => t.Id == typeId))
            {
                throw new InvalidOperationException("This Pokemon is not linked to that Type.");
            }


            // Removes the relationship only
            // Does not delete the Pokémon or the Type
            pokemon.Types.Remove(poketype);
            _context.SaveChanges();
        }
    }
}
