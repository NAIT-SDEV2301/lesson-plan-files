# Iteration 5 – Input Handling and Service Validation

SDEV2301 Assignment 1 Pokémon Practice – Iteration 5 Reference Solution

## Implemented Features

Includes all features from Iterations 1–4, plus:

- Use `int.TryParse()` to handle nonnumeric and out-of-range numeric input without crashing.
- Validate menu selections to accept only options `0` through `7`.
- Reject blank or whitespace-only Pokémon and Type names.
- Trim names and reject duplicates regardless of capitalization or surrounding spaces.
- Add service-layer validation for missing Pokémon and Type IDs.
- Prevent the same Type from being linked to a Pokémon more than once.
- Reject attempts to unlink a relationship that does not exist.
- Throw appropriate exceptions from service methods when business rules are violated.
- Catch expected exceptions in the console application and display meaningful error messages.
- Allow users to continue using the application after invalid input.
- Preserve valid Pokémon, Types, and relationships in SQLite.

## Run the Application

From the `iteration-05` folder:

```bash
dotnet run --project PokemonPractice.ConsoleApp
```

The application creates a SQLite database at `PokemonPractice.ConsoleApp/pokemon.db` on its first run.

To reset the practice data, close the application and delete the generated `pokemon.db` file.

## Success Check

1. Enter `abc`, a very large integer, and `9` at the main menu. Verify that invalid choices are rejected and the user can try again.
2. Try adding a Pokémon with an empty or whitespace-only name. Verify that it is not saved.
3. Add `Pikachu`, then try adding ` pikachu `. Verify that the duplicate is rejected.
4. Add `Water`, then try adding ` WATER `. Verify that the duplicate Type is rejected.
5. Select option `3` and enter a nonnumeric Pokémon ID. Verify that the application asks for another number.
6. Attempt to link a nonexistent Pokémon or Type ID. Verify that an appropriate error message appears and no relationship is created.
7. Create a valid Pokémon–Type relationship, then attempt to create the same relationship again. Verify that the duplicate is rejected.
8. Unlink the relationship, then attempt to unlink it again. Verify that the second attempt reports that the relationship does not exist.
9. After each invalid operation, perform a valid operation to verify that the application remains usable.
10. Exit and restart the application. Verify that valid Pokémon, Types, and relationships remain saved.

## Service Validation Check

Temporarily call `PokemonService.AddPokemon(" ")` and `PokeTypeService.AddType(" ")` directly inside a `try/catch` block.

Verify that both methods reject blank names without saving records. Remove the temporary test calls afterward.

For the complete exercise instructions, refer to the **SDEV2301 Assignment 1 Pokémon Practice Guide**.
