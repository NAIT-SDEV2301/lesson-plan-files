# Pokémon practice: build one working milestone at a time

**SDEV2301 • Optional, self-paced practice • Five iterations**

Use this exercise when you need a small example of how to turn a description into working code. You may work through all five stages or use one stage to resolve a specific gap. No submission is required for this optional resource.

**Your goal:** build a console application that stores Pokémon and Types, then connects them. A Pokémon can have several Types, and a Type can belong to several Pokémon.

## What the application should do

Imagine you are keeping a small Pokémon catalogue. A **Pokémon** is a named creature, such as Pikachu or Gyarados. A **Type** is a category, such as Electric, Water, or Flying. Store the creatures and categories separately so that a Type can be reused for several Pokémon.

The finished application lets a user work with this catalogue through a repeating text menu:

| Option | What the user can do | Expected result |
| --- | --- | --- |
| 1. Add Pokémon | Enter a Pokémon name | Save a Pokémon with an automatically generated ID. |
| 2. Add Type | Enter a Type name | Save a Type with an automatically generated ID. |
| 3. Link Type to Pokémon | Select an existing Pokémon ID and Type ID | Save a connection between those two records. |
| 4. Unlink Type from Pokémon | Select an existing connected pair of IDs | Remove that connection; keep the Pokémon and Type records. |
| 5. List Pokémon with Types | View the catalogue and its connections | Show every Pokémon with its Type names, or `(no types)` if it has none. |
| 6. List Pokémon | View the saved creatures | Show their IDs and names alphabetically by name. |
| 7. List Types | View the saved categories | Show their IDs and names alphabetically by name. |
| 0. Exit | Finish using the application | End the program. |

**Example session:** add Gyarados and Squirtle, then add Water and Flying. Use the IDs shown in the lists to link Gyarados to both Water and Flying, and Squirtle to Water. The relationship list should show:

```text
Gyarados: Water, Flying
Squirtle: Water
```

The order of Type names within a row may differ. Unlink Gyarados from Flying and its row should show only Water. Flying must still appear in the Type list. Unlink Gyarados from Water as well and its row should show `(no types)`.

**Rules for the finished application:** start with an empty catalogue. Save records and connections in a local SQLite database so they remain available after closing and restarting the program. Names must be nonblank and unique within their own list after trimming spaces and ignoring case. A Pokémon can have any number of Types for this exercise; a Type can be shared by any number of Pokémon. Allow each pair to be linked once. Explain invalid input, missing IDs, duplicate links, and attempts to remove an absent link, then let the user continue.

Build toward this behaviour gradually: first the menu, then Pokémon, then Types, then connections, and finally validation. Earlier milestones deliberately assume valid input. This exercise manages names and connections only; it does not require battles, statistics, editing names, or deleting Pokémon or Type records.

## Before you start

Use Visual Studio 2026 and .NET 10. The application uses Entity Framework Core (EF Core) to read and save data in SQLite. The first package restore needs NuGet access.

This exercise brings together console input/output, selection, repetition, methods, classes, collections, LINQ, EF Core, related data, and exceptions. Refer to the relevant earlier lesson materials whenever you need a reminder.

Create your own console project named `PokemonPractice.ConsoleApp` and solution named `PokemonPractice`. At iteration 2, add a class library named `PokemonPractice.Data` and reference it from the console project. Follow the project and folder names described in the exercise. Add the `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.Sqlite` packages following your course setup instructions. If project setup is your blocker, revisit the EF Core project setup demonstrated in class.

From the solution folder, run:

```text
dotnet run --project PokemonPractice.ConsoleApp
```

Keep database files, `bin`, `obj`, and `.vs` out of Git. Create a `.gitignore` with the appropriate exclusions if needed. Commit source files after each success check.

## Use the same small routine every time

1. Read one requirement and underline the action and the data it needs.
2. Write a short plan: **menu option → console method/input → service method → context/entities → saved result**. Menu-only work needs no service.
3. Predict the result, implement the smallest piece, and run it.
4. Compare actual output and stored data with your prediction. Commit only after the success check passes.
5. If stuck, spend about 10 minutes tracing the problem. Review relevant course examples and use debugging tools to identify what is not working. After the matching reference solution is released, compare the relevant code, then return to your own implementation.

## Iteration 1 — Make the main menu work

**Requirement:** repeat the menu until the user chooses Exit. For now, enter valid menu choices.

**Do:** display options 1 Add Pokémon, 2 Add Type, 3 Link Type to Pokémon, 4 Unlink Type from Pokémon, 5 List Pokémon with Types, 6 List Pokémon, 7 List Types, and 0 Exit. Use a loop and `switch`. Options 1–7 print a short “coming later” message and return to the menu. Option 0 prints Goodbye and ends the loop. Keep input in a small `PromptInt` method.

**Success check:** choose 1, then 7, then 0 in one run. The menu appears again after 1 and 7; no menu appears after 0. You can describe what controls repetition and what controls exit.

**Milestone commit:** `Iteration 1: working menu and exit`

## Iteration 2 — Add and list Pokémon

**Requirement:** enter a Pokémon name, save it, and list saved Pokémon alphabetically. Assume names are nonblank and unique.

**Map it:** “a Pokémon” → `Pokemon` with `Id` and `Name`; “store Pokémon” → `AppDbContext.Pokemons`; “add” → `PokemonService.AddPokemon`; “list” → `PokemonService.ListPokemons`; interaction → menu options 1 and 6 in `Program.cs`.

**Do:** create the Data project, `Models`, `Data`, and `Services` folders. Create the entity and context. Declare the name property as `public string Name { get; set; } = string.Empty;`. Configure SQLite and call `EnsureCreated` once during startup. Pass the same context to your service constructor using a parameter named `context`, and store it in a field named `_context`. In Add, create the object, add it to the DbSet, and call `SaveChanges`. In List, use `OrderBy` and `ToList`; print each returned object's ID and name. Other feature options remain placeholders. No seeding is needed.

**Success check:** list an empty database without an error. Add Pikachu and Bulbasaur, then list: Bulbasaur appears first, and both have IDs. Exit, restart, and list again: both remain. Explain why calling `SaveChanges` matters.

**Milestone commit:** `Iteration 2: persist and list Pokemon`

## Iteration 3 — Add and list Types

**Requirement:** save Type names and list them alphabetically. Assume nonblank, unique names.

**Do:** repeat the pattern with `PokeType` (`Id`, `Name`), `AppDbContext.PokeTypes`, `PokeTypeService.AddType`, and `PokeTypeService.ListPokeTypes`. Initialize `Name` to `string.Empty` and use the same `context` parameter and `_context` field naming. Connect menu options 2 and 7. Use `PokeType` as the C# name so it is clear you mean your own entity.

**Success check:** add Water, Flying, and Electric. List shows Electric, Flying, Water with IDs. Pokémon options still work. Restart and confirm Types persist.

**Milestone commit:** `Iteration 3: persist and list Types`

## Iteration 4 — Link, view, and unlink relationships

**Requirement:** connect existing Pokémon and Types, show every Pokémon with its Type names, and remove a connection without deleting either entity. Assume IDs exist, links are new when added, and links exist when removed.

**Do:** add `Pokemon.Types` and `PokeType.Pokemons` as initialized lists. Configure `HasMany(p => p.Types).WithMany(t => t.Pokemons)` in `OnModelCreating`. EF Core manages a join table; this example has no explicit join class. Create `PokemonTypeService` using the shared context. Display both entity lists before asking for IDs. Retrieve the selected Pokémon together with its saved Types using `Include`, then select its ID with the familiar `First` method. Retrieve the Type by its ID using `Find`. Add or remove the Type in the navigation collection, then call `SaveChanges`. Implement `PokemonService.ListPokemonWithTypes` with `Include`; print `(no types)` for an empty list. Wire options 3, 4, and 5.

**Loading an existing relationship:** keep related-data retrieval in the query:

```csharp
var pokemon = _context.Pokemons
    .Include(p => p.Types)
    .First(p => p.Id == pokemonId);
```

`Include` fetches the Pokémon's saved Types along with the Pokémon. `First` returns the Pokémon whose ID matches. It throws an exception if there is no match, which is acceptable at this milestone because iteration 4 assumes valid IDs. Iteration 5 adds handling for missing records. Load these connections before changing them so unlinking also works immediately after restarting the application.

**Success check:** add Gyarados, Pikachu, and Squirtle plus Water, Flying, and Electric. Link Gyarados to Water and Flying, Squirtle to Water, and Pikachu to Electric. This proves both sides can have multiple connections. Restart and confirm the links persist. Unlink Gyarados–Flying: Gyarados still has Water, Flying still exists in the Type list, and Gyarados still exists in the Pokémon list. Unlink Gyarados–Water: the relationship list now shows Gyarados with `(no types)`.

**Explain:** why is `Include` needed? Why does removing a navigation item differ from removing a Pokémon from its DbSet?

**Milestone commit:** `Iteration 4: link and unlink Pokemon Types`

## Iteration 5 — Handle invalid input and enforce service rules

**Requirement:** expected user mistakes produce a useful message and let the user continue, without saving invalid data.

**Do:** replace parsing with `TryParse` loops; require menu numbers 0–7 and nonblank trimmed names. Keep these console concerns in `Program.cs`. Add service guards for blank names, case-insensitive duplicate names after trimming, missing Pokémon/Type IDs, repeated links, and removing an absent link. Keep services free of console prompts. Throw an appropriate exception before changing data; catch expected exceptions at the menu boundary and show their messages. Initializing `Name` to `string.Empty` gives it a starting value; the service must still reject blank names before saving.

**Why the lookup changes here:** iteration 4 used `First` because it assumed that the Pokémon ID existed. In iteration 5, a missing ID is an expected user mistake. Change that lookup to `FirstOrDefault` so the service can check for a missing result and give a clear message:

```csharp
var pokemon = _context.Pokemons
    .Include(p => p.Types)
    .FirstOrDefault(p => p.Id == pokemonId)
    ?? throw new KeyNotFoundException($"Pokemon with ID {pokemonId} was not found.");
```

For these entity objects, `FirstOrDefault` returns `null` when no record matches. The `?? throw` expression throws the specified exception only when that result is `null`; the menu catches it and displays the message. `First` throws immediately if no record matches. Use `FirstOrDefault` when your code needs to handle a missing record deliberately; this is a validation choice, not a replacement for every use of `First`. The Type lookup still uses `Find`, which also returns `null` when the ID does not exist, and checks that result in the same way.

**Success check:** try each input below, then perform a valid action to prove the program remains usable.

| Try | Expected result |
| --- | --- |
| Menu `abc`, a very large integer, or `9` | Clear message and another prompt |
| Empty or spaces-only name | Another prompt; nothing saved |
| `Pikachu`, then ` pikachu ` | One Pokémon; duplicate rejected |
| `Water`, then ` WATER ` | One Type; duplicate rejected |
| Nonnumeric relationship ID | Another numeric prompt |
| Pokémon ID `-1`, then a nonexistent Type ID with an existing Pokémon ID | Missing-entity messages; no new link |
| Add the same link twice | Duplicate-link message; only one connection |
| Unlink the same pair twice | Second attempt explains the connection is absent |

To check service validation separately from prompts, temporarily call `AddPokemon(" ")` and `AddType(" ")` directly inside a try/catch before the menu. Each should throw before saving. Remove those temporary calls afterwards. Console validation alone is not enough because a service can be called from other code.

**Milestone commit:** `Iteration 5: validate input and service operations`

## Database and reference solutions

This practice exercise has five iterations. Each iteration builds on the previous one, gradually adding new features to the application. All five sets of requirements are available now, so you can work ahead at your own pace.

**Attempt each iteration before reviewing its completed solution.** Your goal is to learn how to turn requirements into working code, not to reproduce an existing solution.

### When reference solutions become available

- We will introduce individual iterations during class.
- You are encouraged to attempt each iteration independently using the requirements and success checks in this handout.
- The completed reference solution for an iteration will normally be published on GitHub at the following class.
- Released solutions will remain available for review and may be updated if corrections are needed.
- This is optional practice; no submission is required.

The GitHub repository will contain a separate folder for each **released** iteration (`iteration-01` through `iteration-05`). Each folder is a complete, cumulative snapshot that you can run independently. The repository link will be shared through Brightspace or Teams when solutions begin to be released.

**Reference solutions are learning resources, not code to copy into Assignment 1.** Use them to understand concepts and development techniques, then implement your assignment requirements independently.

### Database setup between iterations

Start with an empty local SQLite database in each iteration and enter your own test data. Use the IDs displayed by the application rather than assuming specific numbers.

`EnsureCreated` creates the database schema when it does not already exist; it does **not** update an existing schema. When continuing **your own project** from Iteration 2 to 3 or from Iteration 3 to 4:

1. Stop the application.
2. Delete only your generated `PokemonPractice.ConsoleApp/pokemon.db` database file.
3. Run the application again to create the updated schema.
4. Re-enter your practice data.

Each released reference folder uses its own database. Do not copy database files between iteration folders. Database migrations are outside the scope of this exercise.

### How to use a released solution

1. Review the success checks for the iteration.
2. Compare the relevant classes and methods with your own implementation.
3. Identify why the implementations behave differently.
4. Make and test changes in **your own code**.

More than one implementation may be correct. If time is short, run a released stage, trace one action through its files, and explain what changed from the previous stage. You do not need to rebuild all five stages to use the references for learning.

**Finish:** commit each working milestone and explain one requirement-to-code path without looking at the solution. Apply the same development process when building another application independently.
