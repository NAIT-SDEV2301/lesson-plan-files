# Iteration 3 – Add and List Types

SDEV2301 Assignment 1 Pokémon Practice – Iteration 3 Reference Solution

## Implemented Features

Includes all features from Iterations 1 and 2, plus:

- Create a `PokeType` entity with `Id` and `Name` properties in the `Models` folder.
- Add a `PokeTypes` DbSet to `AppDbContext`.
- Create `PokeTypeService` with methods to add and list Types.
- Save Type records to the SQLite database using `SaveChanges()`.
- List Types alphabetically by name using LINQ.
- Implement menu option `2` – Add Type.
- Implement menu option `7` – List Types.
- Preserve Type records between application runs.

## Run the Application

From the `iteration-03` folder:

```bash
dotnet run --project PokemonPractice.ConsoleApp
```

The application creates a SQLite database at `PokemonPractice.ConsoleApp/pokemon.db` on its first run.

To reset the practice data, close the application and delete the generated `pokemon.db` file.

**Note:** Use a new database for Iteration 3 rather than copying one from Iteration 2, because `EnsureCreated()` does not update an existing database schema.

## Success Check

1. Select option `2` and add `Water`.
2. Select option `2` again and add `Flying`.
3. Select option `2` again and add `Electric`.
4. Select option `7` and verify that all three Types appear with their generated IDs, sorted alphabetically:
   - Electric
   - Flying
   - Water
5. Select option `1` to add a Pokémon and option `6` to list Pokémon. Verify that both features from Iteration 2 still work.
6. Exit the application using option `0`.
7. Restart the application and select option `7`. Verify that the three Types are still available.

Menu options `3`, `4`, and `5` remain placeholders for future iterations.

For the complete exercise instructions, refer to the **SDEV2301 Assignment 1 Pokémon Practice Guide**.
