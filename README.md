# Page Turn

A 3D book that shows your pictures and turns its pages with a real bend.

![Page Turn](docs/PageTurn-2-turning.jpg)

The demo is a portfolio you can leaf through by dragging.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#page-turn)**

## Looks

**Paper, Glossy, Parchment, Comic, Night.**

## Use it

1. Add **Effects > Page Turn Book** to an empty object and assign `Assets/PageTurn/Runtime/Resources/PageTurn.mat`.
2. Drop your pictures into `Pages`, in reading order. Match `Page Size` to their shape.
3. Call `Next()` and `Prev()`, or `Drag(direction, amount)` then `Release()` to follow a finger.

**Try changing:** `Seconds`, `Paper` and `Cover`.

## Which part does what

| File | Job |
|---|---|
| `Assets/PageTurn/Runtime/PageTurn.shader` | Vertex shader rolls a flat page around the spine; pixel shader makes the paper |
| `Assets/PageTurn/Runtime/PageBook.cs` | Motion: turning, dragging, the lifted corner |

## Get it

- **In another project:** import `Export/PageTurn.unitypackage`
- **Here:** open this folder in Unity and play `Assets/PageTurn/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Page Turn** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/PageTurn/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
