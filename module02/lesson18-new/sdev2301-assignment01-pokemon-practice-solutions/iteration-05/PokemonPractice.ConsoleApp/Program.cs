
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
    5. List All Pokemon and Their Types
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
            try
            {
                pokemonService.AddPokemon(PromptString("Pokemon name: "));

                Console.WriteLine("Pokemon added successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;

        case 2:
            try
            {
                typeService.AddType(PromptString("Type name: "));

                Console.WriteLine("Type added successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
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

            try
            {
                linkService.LinkTypeToPokemon(
                    PromptInt("Pokemon ID: "),
                    PromptInt("Type ID: "));

                Console.WriteLine("Relationship updated.");
            }
            catch (Exception ex) when (
                ex is ArgumentException
                or InvalidOperationException
                or KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
            }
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

            try
            {
                linkService.UnlinkTypeFromPokemon(
                    PromptInt("Pokemon ID: "),
                    PromptInt("Type ID: "));

                Console.WriteLine("Relationship updated.");
            }
            catch (Exception ex) when (
                ex is ArgumentException
                or InvalidOperationException
                or KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
            }
            break;

        case 5:
            foreach (var pokemon in pokemonService.ListPokemonWithTypes())
            {
                var typeNames = pokemon.Types.Count == 0
                    ? "(no types)"
                    : string.Join(", ",
                        pokemon.Types.Select(t => t.Name));

                Console.WriteLine($"{pokemon.Name}: {typeNames}");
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

    Console.WriteLine();
}

// Prompt for a nonblank string.
static string PromptString(string label)
{
    var validInput = false;
    var value = string.Empty;

    while (!validInput)
    {
        Console.Write(label);
        value = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(value))
        {
            Console.WriteLine("Please enter a value.");
        }
        else
        {
            validInput = true;
        }
    }

    return value;
}

// Prompt for a valid integer.
static int PromptInt(string label)
{
    var validInput = false;
    var value = 0;

    while (!validInput)
    {
        var input = PromptString(label);

        if (int.TryParse(input, out value))
        {
            validInput = true;
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }

    return value;
}
