# Spiral Drawer

Draws a spiral with a `LineRenderer`. The spiral starts at one point and winds in towards another one, which is its center.

```csharp
spiralDrawer.Draw(startPosition, endPosition);
spiralDrawer.OnDrawingEnded += OnSpiralDrawn;
```

## Settings

| Setting | Description |
|---|---|
| `Point Count` | Number of points of the line. More points give a smoother spiral. |
| `Turn Distance` | How much closer to the center the spiral gets on every turn. A smaller value gives more turns. |
| `Draw Duration` | Seconds the drawing takes. `0` draws it at once. |
| `Clockwise` | Direction of the turns. |

## Notes

- The spiral is drawn in the plane of the start and end positions (X and Y), so it is meant for 2D.
- `Clear()` removes the line and cancels a drawing in progress.
