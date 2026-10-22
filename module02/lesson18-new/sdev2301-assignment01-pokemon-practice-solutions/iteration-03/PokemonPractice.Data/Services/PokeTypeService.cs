using PokemonPractice.Data.Data;
using PokemonPractice.Data.Models;

namespace PokemonPractice.Data.Services
{
    public class PokeTypeService
    {
        private readonly AppDbContext _context;
        public PokeTypeService(AppDbContext context)
        {
            _context = context;
        }

        public PokeType AddType(string typeName)
        {
            // Adds a Pokémon type
            var poketype = new PokeType
            {
                Name = typeName.Trim()
            };
            _context.PokeTypes.Add(poketype);
            _context.SaveChanges();
            return poketype;
        }

        public List<PokeType> ListPokeTypes()
        {
            return _context.PokeTypes
                .OrderBy(p => p.Name)
                .ToList();
        }
    }
}
