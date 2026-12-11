# Migration & Scene Setup Guide — Draggable Placement Architecture

## What Changed

| Old System | New System | Notes |
|------------|------------|-------|
| `PlacementController` | `PlacementManager` | Orchestrates flow; no direct input reads |
| `PlacementController` (input) | `MouseInputController` | All input isolated here |
| *(none)* | `IInputController` | Interface for future touch support |
| *(none)* | `PlacementValidator` | Stateless validation, replaces inline checks |
| *(none)* | `DraggableItem` | Runtime component added during drag |
| *(none)* | `PlacementFactory` | Creates the dragged object from a `PlaceableItem` |
| *(none)* | `PlacementInputHandler` | Optional: click a placed item to pick it up |
| `GridManager` | `GridManager` (refactored) | Same API, cleaner bounds/gizmos |
| `PlacementPreview` | `PlacementPreview` (unchanged) | Green/red material feedback |
| `PlaceableItem` | `PlaceableItem` (unchanged) | ScriptableObject, no changes needed |

---

## Migration Steps

### Step 1 — Remove old scripts from your scene

1. Select `PlacementSystem` in the Hierarchy
2. Remove the **PlacementController** component (click the three-dot menu → Remove Component). The script has been deleted, so it may show as **Missing (Mono Script)**; remove it the same way.
3. Do the same for **PlacementUIManager** and **DragTest** if your scene has them.
4. Keep **GridManager** — it has been updated in place

### Step 2 — Get the new scripts

Pull or copy the latest `Scripts` and `Editor` folders into your project, for example by running `git pull` in your copy of this repository.

Unity will recompile. Expect a brief error until Step 3 is complete.

### Step 3 — Add new components to PlacementSystem

Select `PlacementSystem` in the Hierarchy and add these components:

1. **MouseInputController**
2. **PlacementValidator**
3. **PlacementFactory**
4. **PlacementManager**
5. **PlacementInputHandler** (optional, for picking up placed items)

### Step 4 — Configure MouseInputController

| Field | Value |
|-------|-------|
| Main Camera | Drag `Main Camera` from Hierarchy |
| Ground Layer Mask | Select `Ground` only |
| Raycast Distance | `1000` |

### Step 5 — Verify PlacementManager auto-wires

PlacementManager, PlacementFactory, PlacementValidator and PlacementInputHandler use `FindAnyObjectByType` to locate each other automatically. No manual wiring needed unless you have multiple instances.

### Step 6 — Update any inventory integration

If you have `InventoryUI` calling `placementController.SelectItem(item)`, update it to call:

```csharp
placementManager.BeginPlacement(item);
```

Replace the `[SerializeField] private PlacementController` reference with:

```csharp
[SerializeField] private PlacementManager placementManager;
```

---

## Scene Setup (Fresh Project)

### Required GameObjects

```
Scene
├── Main Camera          (tag: MainCamera)
├── Directional Light
├── Ground               (3D Plane, Layer: Ground, has MeshCollider)
└── PlacementSystem      (Empty GameObject)
    ├── GridManager
    ├── MouseInputController
    ├── PlacementValidator
    ├── PlacementFactory
    ├── PlacementManager
    └── PlacementInputHandler   (optional)
```

### Ground Layer

1. Select the `Ground` plane
2. In the Inspector, click **Layer → Add Layer**
3. Add `Ground` to an empty slot
4. Assign the `Ground` layer to the plane
5. Set **MouseInputController → Ground Layer Mask** to `Ground`

### GridManager Settings

| Field | Recommended Value |
|-------|------------------|
| Grid Width | 20 |
| Grid Height | 20 |
| Cell Size | 1 |
| Grid Origin | X: -10, Y: 0, Z: -10 |

---

## How to Start Placement

### From a script (e.g., InventoryUI button click):

```csharp
[SerializeField] private PlacementManager placementManager;
[SerializeField] private PlaceableItem    itemToPlace;

void OnItemButtonClicked()
{
    placementManager.BeginPlacement(itemToPlace);
}
```

### Picking up an existing object:

This happens automatically when `PlacementInputHandler` is in the scene. When the player left-clicks on a placed object while nothing is being dragged, it detects the hit and calls `PlacementManager.PickUp()`.

---

## Controls

| Action | Input |
|--------|-------|
| Drag item | Move mouse |
| Confirm placement | Left-click (when preview is green) |
| Cancel placement | Right-click or Escape |
| Rotate 90° | R key |
| Pick up placed object | Left-click on it |

---

## Adding Touch Support (Future)

1. Create a new class `TouchInputController : MonoBehaviour, IInputController`
2. Implement all interface members using `Touchscreen.current`
3. In the scene, swap `MouseInputController` for `TouchInputController`
4. No other scripts need to change — they all depend on `IInputController`

---

## Architecture Rules (Keep These)

- `DraggableItem` **never** reads `Mouse.current` or `Input.*` directly
- `PlacementManager` **never** calls `occupancyGrid[x,z]` directly — always via `GridManager`
- `PlacementValidator` is **stateless** — no fields, no MonoBehaviour state between calls
- `GridManager` has **no knowledge** of UI, dragging, input, or inventory
