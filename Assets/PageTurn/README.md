# Page Turn

A 3D book that shows your pictures and turns its pages with a real bend.

## Looks

**Paper, Glossy, Parchment, Comic, Night.**

## Use it

1. Add **Effects > Page Turn Book** to an empty object and assign `Runtime/Resources/PageTurn.mat`.
2. Drop your pictures into `Pages`, in reading order. Match `Page Size` to their shape.
3. Call `Next()` and `Prev()`, or `Drag(direction, amount)` then `Release()` to follow a finger.

**Try changing:** `Seconds`, `Paper` and `Cover`.

## Which part does what

| File | Job |
|---|---|
| `Runtime/PageTurn.shader` | Vertex shader rolls a flat page around the spine; pixel shader makes the paper |
| `Runtime/PageBook.cs` | Motion: turning, dragging, the lifted corner |

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
