# Furniture Database Tool

An editor tool made to add furniture to the objects database of a game (Garbage Friends) without creating its prefabs and database entries by hand. It also includes a batch edit to change a property of many prefabs at once. It is not meant to be reused as it is: it is an example of a tool for a production pipeline.

| Script | What it does |
|---|---|
| `ObjectsDatabase` | Asset with the list of objects (`ObjectData`): name, id, size, prefabs, icon and options. |
| `Editor/FurnitureDatabaseWindow` | Editor window (`Tools > Furniture Database`). |
| `Editor/FurnitureFactory` | Creates the prefabs and calculates the id of a new entry. |

## What it does

- **Add Furniture to Database**: from a base prefab and a sprite it creates a new prefab (and a rotated one with the sprite flipped, if it can be rotated) in the chosen folder and adds the entry to the database with the next free id. The ids have a range for each type: floors `0-99`, walls `100-199` and furniture `200+`.
- **Batch Edit**: applies the `BatchOperation` method to every prefab in a list. To change a property of all the prefabs, edit that method (the example moves the sprite child back to the center of the prefab).

The window validates the data before enabling the button, supports undo, and marks the database as modified so the changes are saved.

## Usage

1. Open `Tools > Furniture Database`.
2. Assign the database, the base prefab (it needs a `SpriteRenderer`, on the root or a child) and the output folder.
3. Fill in the data of the new furniture and press **Add Furniture to Database**.
