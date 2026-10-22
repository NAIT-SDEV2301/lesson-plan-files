# Iteration 4 – Link, List Relationships, and Unlink

SDEV2301 Assignment 1 Pokémon Practice – Iteration 4 Reference Solution

## Implemented Features

Includes all features from Iterations 1–3, plus:

- Add navigation properties to `Pokemon` and `PokeType` to represent their many-to-many relationship.
- Configure the many-to-many relationship in `AppDbContext` using `HasMany()` and `WithMany()`.
- Create `PokemonTypeService` with methods to link and unlink Pokémon and Types.
- Use `Include()` to load Pokémon with their associated Types.
- Save relationship changes to the SQLite database using `SaveChanges()`.
- Implement menu option `3` – Link Type to Pokémon.
- Implement menu option `4` – Unlink Type from Pokémon.
- Implement menu option `5` – List Pokémon with Types.
- Display `(no types)` for Pokémon without any associated Types.
- Preserve relationships between application runs.

## Run the Application

From the `iteration-04` folder:

```bash
dotnet run --project PokemonPractice.ConsoleApp
```

The application creates a SQLite database at `PokemonPractice.ConsoleApp/pokemon.db` on its first run.

To reset the practice data, close the application and delete the generated `pokemon.db` file.

**Note:** Use a new database for Iteration 4 rather than copying one from Iteration 3, because `EnsureCreated()` does not update an existing database schema.

## Success Check

1. Add three Pokémon using option `1`:
   - Gyarados
   - Pikachu
   - Squirtle
2. Add three Types using option `2`:
   - Water
   - Flying
   - Electric
3. Use option `3` to create these relationships:
   - Gyarados → Water
   - Gyarados → Flying
   - Squirtle → Water
   - Pikachu → Electric
4. Use option `5` to verify the relationships:

   ```text
   Gyarados: Water, Flying
   Pikachu: Electric
   Squirtle: Water
   ```

   The order of Types may differ.

5. Exit and restart the application. Use option `5` to verify that the relationships persist.
6. Use option `4` to unlink Gyarados from Flying.
7. Use option `5` to verify that Gyarados still has Water.
8. Use options `6` and `7` to verify that Gyarados and Flying still exist.
9. Unlink Gyarados from Water and verify that option `5` displays:

   ```text
   Gyarados: (no types)
   ```

Menu options `1` through `7` are now implemented. Input validation and handling invalid IDs or relationships will be added in Iteration 5.

For the complete exercise instructions, refer to the **SDEV2301 Assignment 1 Pokémon Practice Guide**.
