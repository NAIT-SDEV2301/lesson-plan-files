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
            // This iteration assumes the entered IDs exist.
            var pokemon = _context.Pokemons
                .Include(p => p.Types)
                .First(p => p.Id == pokemonId);

            var poketype = _context.PokeTypes.Find(typeId)!;


            // Links a Pokémon to a Type
            pokemon.Types.Add(poketype);
            _context.SaveChanges();
        }

        public void UnlinkTypeFromPokemon(int pokemonId, int typeId)
        {
            // Include loads the saved Types together with the selected Pokemon.
            // This iteration assumes the entered IDs exist.
            var pokemon = _context.Pokemons
                .Include(p => p.Types)
                .First(p => p.Id == pokemonId);

            var poketype = _context.PokeTypes.Find(typeId)!;

            // Removes the relationship only
            // Does not delete the Pokémon or the Type
            pokemon.Types.Remove(poketype);
            _context.SaveChanges();
        }
    }
}
