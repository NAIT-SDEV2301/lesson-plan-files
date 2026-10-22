# Iteration 2 – Add and List Pokémon

SDEV2301 Assignment 1 Pokémon Practice – Iteration 2 Reference Solution

## Implemented Features

Includes all features from Iteration 1, plus:

- Create a `Pokemon` entity with `Id` and `Name` properties in the `Models` folder.
- Create `AppDbContext` to configure EF Core with SQLite.
- Create `PokemonService` with methods to add and list Pokémon.
- Save Pokémon records to the SQLite database using `SaveChanges()`.
- List Pokémon alphabetically by name using LINQ.
- Implement menu option `1` – Add Pokémon.
- Implement menu option `6` – List Pokémon.
- Preserve Pokémon records between application runs.

## Run the Application

From the `iteration-02` folder:

```bash
dotnet run --project PokemonPractice.ConsoleApp
```

The application creates a SQLite database at `PokemonPractice.ConsoleApp/pokemon.db` on its first run.

To reset the practice data, close the application and delete the generated `pokemon.db` file.

## Success Check

1. Select option `6` and verify that an empty Pokémon list displays without errors.
2. Select option `1` and add `Pikachu`.
3. Select option `1` again and add `Bulbasaur`.
4. Select option `6` and verify that both Pokémon appear with their generated IDs, sorted alphabetically:
   - Bulbasaur
   - Pikachu
5. Exit the application using option `0`.
6. Restart the application and select option `6`. Both Pokémon should still appear.

Menu options `2`, `3`, `4`, `5`, and `7` remain placeholders for future iterations.

For the complete exercise instructions, refer to the **SDEV2301 Assignment 1 Pokémon Practice Guide**.
