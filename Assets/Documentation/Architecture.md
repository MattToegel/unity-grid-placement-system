# Grid-Based Placement System - Architecture

This document explains the architecture and design decisions of the grid-based placement system.

## System Overview

The placement system is designed as a modular, extensible framework for grid-based item placement in Unity. It separates concerns into distinct components, each with a specific responsibility.

## Component Hierarchy

```
PlacementSystem (Empty GameObject)
├── GridManager (Component)
│   ├── Manages grid data structure
│   ├── Tracks occupancy
│   └── Provides coordinate conversion
├── MouseInputController (Component)
│   ├── Reads mouse and keyboard input
│   └── Raycasts the cursor onto the ground
├── PlacementValidator (Component)
│   └── Checks bounds and occupancy
├── PlacementFactory (Component)
│   └── Creates the dragged preview object
├── PlacementManager (Component)
│   ├── Runs the placement flow (start, confirm, cancel, pick up)
│   └── Fires events
└── PlacementInputHandler (Component, optional)
    └── Picks up a placed item when it is clicked
```

The components find each other with `FindAnyObjectByType` in `Awake()`, so their dependency fields can be left empty.

## Core Components

### GridManager

**Responsibility:** Maintain the grid state and provide grid-related queries.

**Key Features:**
* Stores a 2D boolean array representing cell occupancy.
* Provides bidirectional conversion between world positions and grid coordinates.
* Validates placement areas before allowing placement.
* Tracks placed items for later retrieval or removal.

**Design Decisions:**
* Uses a simple 2D boolean array for occupancy tracking, providing O(1) lookup time.
* Stores placed items in a dictionary keyed by grid position for quick retrieval.
* Gizmo visualization helps debug grid alignment in the scene editor.

### PlacementManager

**Responsibility:** Coordinate the placement workflow.

**Key Features:**
* Starts placement of a new item with `BeginPlacement()`, or of an existing one with `PickUp()`.
* Updates `GridManager` occupancy when a placement is confirmed. It is the only class that does.
* Restores the item's original position when a move is cancelled.
* Fires `OnItemPlaced`, `OnItemPickedUp`, `OnPlacementCancelled`, `OnDragStarted` and `OnDragEnded`.

**Design Decisions:**
* Holds state only. Input, object creation and validation are delegated to the components below.

### MouseInputController

**Responsibility:** Read player input.

**Key Features:**
* Raycasts from the camera to the ground layer each frame and caches the hit point.
* Exposes confirm (left click), cancel (right click / Escape), rotate (R) and pick-up through `IInputController`.

**Design Decisions:**
* Uses the Input System package. All other scripts depend on `IInputController`, so a touch or gamepad controller can replace it.

### PlacementValidator

**Responsibility:** Decide whether an item fits at a grid position.

**Key Features:**
* `Validate()` checks that the area is in bounds and not occupied, and returns a `ValidationResult` with a reason.
* Ignores an item's own cells while it is being moved.

**Design Decisions:**
* Stateless: it holds no data between calls.

### PlacementFactory and DraggableItem

**Responsibility:** Create and drive the object being dragged.

**Key Features:**
* `PlacementFactory` instantiates the item's prefab, adds `PlacementPreview` and `DraggableItem`, and disables colliders during the drag.
* `DraggableItem` snaps to the grid each frame, asks `PlacementValidator` for validity, handles rotation, and raises confirm/cancel events for `PlacementManager`.

### PlacementInputHandler

**Responsibility:** Optional pick-up support.

**Key Features:**
* When nothing is being dragged and the player clicks, raycasts for a placed item and calls `PlacementManager.PickUp()`.

### PlaceableItem

**Responsibility:** Define item properties in a reusable, inspector-friendly format.

**Key Features:**
* Stores item metadata (ID, prefab, size, display name, icon).
* Implements `OnValidate()` to auto-generate IDs and enforce minimum size.
* Serializable as a ScriptableObject for easy creation in the editor.

**Design Decisions:**
* Uses ScriptableObject instead of a data class for better editor integration.
* Size is stored as `Vector2Int` to match grid coordinates.
* Display name and icon support UI integration without coupling to UI code.

### PlacementPreview

**Responsibility:** Provide visual feedback for placement validity.

**Key Features:**
* Dynamically creates semi-transparent materials (green/red).
* Updates material based on validity state.
* Disables colliders and scripts on the preview to prevent interference.

**Design Decisions:**
* Attached dynamically to the preview object, avoiding prefab modification.
* Creates materials at runtime to avoid asset dependencies.
* Uses material color (not shader) for simplicity and performance.

### RotationHandler

**Responsibility:** Provide utility functions for rotation calculations.

**Key Features:**
* Supports 0°, 90°, 180°, 270° rotations.
* Calculates size adjustments for rotated items.
* Provides offset calculations for center-based rotation.

**Design Decisions:**
* Implemented as a static utility class for stateless operations.
* Separates rotation logic from the controller for reusability.
* Supports future extensions (e.g., diagonal rotations, custom angles).

### UI Integration

The placement system has no UI of its own. Anything that calls `PlacementManager.BeginPlacement(item)` can start placement: a single button (see **QuickStart.md**) or the inventory UI (see **InventoryUIIntegrationGuide.md**).

## Data Flow

### Placement Workflow

1. **Item Selection**: A UI button or other code calls `PlacementManager.BeginPlacement(item)`.
2. **Preview Creation**: `PlacementFactory` instantiates the item's prefab and adds `DraggableItem` and `PlacementPreview`.
3. **Mouse Tracking**: Each frame, `MouseInputController` raycasts to find the mouse position on the ground.
4. **Grid Snapping**: `DraggableItem` converts the hit point to grid coordinates.
5. **Validity Check**: `PlacementValidator` checks bounds and occupancy.
6. **Preview Update**: The preview position and material are updated.
7. **Rotation**: User presses R to rotate; size is adjusted accordingly.
8. **Placement**: User clicks to place; `PlacementManager` marks the area as occupied in `GridManager` and registers the item.
9. **Event Firing**: `OnItemPlaced` event is invoked for external systems to react.

### Pick-Up Workflow

1. **Click**: `PlacementInputHandler` detects a click on a placed item.
2. **Free Cells**: `PlacementManager.PickUp()` marks the item's cells as unoccupied so it doesn't block itself.
3. **Drag**: The item is dragged like a new one (steps 3–7 above).
4. **Confirm or Cancel**: Confirming places it at the new position; cancelling returns it to its original cells.
5. **Event Firing**: `OnItemPickedUp`, then `OnItemPlaced` or `OnPlacementCancelled`.

## Coordinate Systems

### Grid Coordinates
* Cell (0, 0) starts at `GridManager.GridOrigin`.
* Grid X follows world X; grid Y follows world Z.
* Used for occupancy checks and placement validation.

### World Coordinates
* Origin at `GridManager.GridOrigin`.
* Y-axis is up (standard Unity convention).
* Used for raycasting and GameObject positioning.

### Conversion
* **World to Grid**: Subtract origin, divide by cell size, round down (floor).
* **Grid to World**: Multiply by cell size, add origin, add half cell size for center.

## Extensibility

The system is designed to be extended without modifying core code:

### Adding Custom Placement Logic
```csharp
public class CustomPlacementLogic : MonoBehaviour
{
    private PlacementManager placementManager;
    
    private void Start()
    {
        placementManager = FindAnyObjectByType<PlacementManager>();
        placementManager.OnItemPlaced += HandleCustomLogic;
    }
    
    private void HandleCustomLogic(PlacedItem item)
    {
        // Custom logic here
    }
}
```

### Adding Custom Validation
Add checks to `PlacementValidator.Validate()` and return `ValidationResult.Fail("reason")` when they fail. The preview turns red automatically.

### Adding Custom Preview Visualization
Replace `PlacementPreview` with a custom component that provides different visual feedback (e.g., particle effects, sound).

## Performance Considerations

* **Occupancy Checks**: O(n) where n is the area size. Acceptable for typical grid sizes.
* **Raycasting**: Single raycast per frame. Optimized by limiting to ground layer.
* **Material Creation**: Done once during preview creation, not every frame.
* **Memory**: Grid occupancy is a 2D boolean array; for a 100x100 grid, this is ~10 KB.

## Future Enhancements

* **Undo/Redo System**: Store placement history and implement undo/redo functionality.
* **Multi-Layer Grids**: Support stacked grids for vertical placement.
* **Pathfinding Integration**: Calculate walkable paths around placed items.
* **Performance Optimization**: Use spatial hashing for large grids.
* **Advanced Rotation**: Support arbitrary rotation angles or diagonal placement.
