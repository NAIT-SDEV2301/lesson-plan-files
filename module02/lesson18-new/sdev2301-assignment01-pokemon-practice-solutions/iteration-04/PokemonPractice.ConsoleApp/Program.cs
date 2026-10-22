using Microsoft.EntityFrameworkCore;
using PokemonPractice.Data.Data;
using PokemonPractice.Data.Services;

// One database per extracted iteration. No automatic seed data.
var dbPath = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory,
    "..", "..", "..", "pokemon.db"));
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite($"Data Source={dbPath}")
    .Options;
using var context = new AppDbContext(options);
context.Database.EnsureCreated();
var pokemonService = new PokemonService(context);
var typeService = new PokeTypeService(context);
var linkService = new PokemonTypeService(context);

const string menuOptions = """
    Pokemon Types Application
    1. Add Pokemon
    2. Add Type
    3. Link Type to Pokemon
    4. Unlink Type from Pokemon
    5. List Pokemon with Types
    6. List Pokemon
    7. List Types
    0. Exit
    """;

var exitProgram = false;
while (!exitProgram)
{
    Console.WriteLine(menuOptions);
    var choice = PromptInt("Choice (0-7): ");
    switch (choice)
    {
        case 1:
            pokemonService.AddPokemon(PromptString("Pokemon name: "));
            break;
        case 2:
            typeService.AddType(PromptString("Type name: "));
            break;
        case 3:
            foreach (var pokemon in pokemonService.ListPokemons())
            {
                Console.WriteLine(pokemon);
            }
            foreach (var type in typeService.ListPokeTypes())
            {
                Console.WriteLine(type);
            }
            linkService.LinkTypeToPokemon(PromptInt("Pokemon ID: "), PromptInt("Type ID: "));
            Console.WriteLine("Relationship updated.");
            break;
        case 4:
            foreach (var pokemon in pokemonService.ListPokemons())
            {
                Console.WriteLine(pokemon);
            }
            foreach (var type in typeService.ListPokeTypes())
            {
                Console.WriteLine(type);
            }
            linkService.UnlinkTypeFromPokemon(PromptInt("Pokemon ID: "), PromptInt("Type ID: "));
            Console.WriteLine("Relationship updated.");
            break;
        case 5:
            foreach (var pokemon in pokemonService.ListPokemonWithTypes())
            {
                Console.WriteLine($"{pokemon.Name}: {(pokemon.Types.Count == 0 ? "(no types)" : string.Join(", ", pokemon.Types.Select(t => t.Name)))}");
            }
            break;
        case 6:
            foreach (var pokemon in pokemonService.ListPokemons())
            {
                Console.WriteLine(pokemon);
            }
            break;
        case 7:
            foreach (var type in typeService.ListPokeTypes())
            {
                Console.WriteLine(type);
            }
            break;
        case 0:
            exitProgram = true;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Choose 0 through 7.");
            break;
    }
}

// Iterations 1-4 assume valid input. Validation arrives in iteration 5.
static string PromptString(string label)
{
    Console.Write(label);
    return Console.ReadLine()!.Trim();
}
static int PromptInt(string label)
{
    return int.Parse(PromptString(label));
}
