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
            // Reject blank names
            ArgumentException.ThrowIfNullOrWhiteSpace(typeName, nameof(typeName));

            // Reject duplicate names (case-insensitive)
            if (_context.PokeTypes.Any(t => t.Name.ToLower() == typeName.Trim().ToLower()))
            {
                throw new InvalidOperationException($"A Type with the name '{typeName}' already exists.");
            }

            // Adds a Pokemon type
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
