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
            Console.WriteLine("Option 1: coming in a later iteration.");
            break;
        case 2:
            Console.WriteLine("Option 2: coming in a later iteration.");
            break;
        case 3:
            Console.WriteLine("Option 3: coming in a later iteration.");
            break;
        case 4:
            Console.WriteLine("Option 4: coming in a later iteration.");
            break;
        case 5:
            Console.WriteLine("Option 5: coming in a later iteration.");
            break;
        case 6:
            Console.WriteLine("Option 6: coming in a later iteration.");
            break;
        case 7:
            Console.WriteLine("Option 7: coming in a later iteration.");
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
