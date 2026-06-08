# Code Style Conventions

## C# Naming

| Symbol | Convention | Example |
|---|---|---|
| Class fields | `_camelCase` | `_rigidbody`, `_worldSurfaceSphereController` |
| Method parameters | `camelCase` | `surfaceNormal`, `imageScale` |
| Local variables | `snake_case` | `width_in_units`, `surface_pos` |
| Methods | `PascalCase` | `ConstrainToWorldSurface()` |
| Classes | `PascalCase` | `DynamicObjectController` |

## Notes

- `snake_case` for local variables is an **intentional** choice for readability
  and to visually differentiate locals from parameters within function scope.
- This is a deliberate deviation from standard C# convention, not an oversight.
- Linter warnings for local variable naming can be ignored or suppressed.