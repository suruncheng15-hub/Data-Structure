# Design

## 1. Saved recipe collection

`HashSet<int>` holds the IDs of saved recipes. A set stores each ID once, and its `Add` method returns whether the set changed. `Remove` and `Contains` use the same hash-based lookup. The app can list the IDs in any order, so the collection does not need to maintain a particular order.

## 2. Integration

The title search, ingredient search and protein report query the values in the existing recipe dictionary. Adding a favourite first checks that dictionary for the ID, then puts the ID in the set. The console and tests use the same `IRecipeManager` interface for these operations and for the existing shopping and cooking workflows.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title or ingredient search | Recipe catalogue | O(n) in the number of recipes | Every recipe may need to be checked. Ingredient search can inspect multiple ingredient strings per recipe, and both searches also depend on the text lengths. |
| Check whether a recipe is saved | HashSet | Average O(1) | The hash locates the bucket for the ID. |
| Add a saved recipe | Dictionary and HashSet | Amortized average O(1) | Check the catalogue and insert the ID. A set resize takes longer. |
| Remove a saved recipe | HashSet | Average O(1) | Find the ID by its hash and remove it if present. |
| List saved recipe IDs | HashSet | O(s), where s is the number of saved IDs | Copy the IDs into the returned snapshot. |
