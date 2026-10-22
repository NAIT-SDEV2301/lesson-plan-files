using PokemonPractice.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace PokemonPractice.Data.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // DbSet properties for each entity in the model.
        // EF Core initializes DbSet properties at runtime.
        // = default!; suppresses nullable warnings.
        public DbSet<Pokemon> Pokemons { get; set; }

        public DbSet<PokeType> PokeTypes { get; set; }

    }
}
