# Unity Grid-Based Placement System

A modular grid-based placement system for Unity 6. Place items on a grid with real-time preview, rotation support, and occupancy validation.

> **This is the `quickstart-demo` branch**: a ready-to-open Unity project with the QuickStart scene already set up.
>
> 1. Clone it: `git clone -b quickstart-demo https://github.com/MattToegel/unity-grid-placement-system.git`
> 2. In Unity Hub, choose **Add > Add project from disk** and select the cloned folder. It was made with Unity 6000.6.4; other Unity 6 versions should also work.
> 3. Open `Assets/Scenes/QuickStart.unity` and press **Play**.
> 4. Click **Select Item**, move the mouse over the ground, press **R** to rotate, and click to place.
>
> On this branch the `Scripts`, `Editor` and `Documentation` folders are inside `Assets/`.
>
> **Import into your own project instead:**
>
> 1. Download [`GridPlacementSystem.unitypackage`](https://github.com/MattToegel/unity-grid-placement-system/raw/quickstart-demo/GridPlacementSystem.unitypackage).
> 2. In your Unity 6 project, install **Unity UI**, **Input System** and **Render Pipelines Core** (`Window > Package Manager`), set `Project Settings > Player > Active Input Handling` to **Input System Package (New)**, and restart the editor.
> 3. Choose `Assets > Import Package > Custom Package...`, pick the downloaded file, and click **Import**.
> 4. Open `Assets/Scenes/QuickStart.unity` and press **Play**.
>
> To rebuild the package after changing code, use `Tools > Placement System > Export Unity Package` in this project.

## Features

* **Grid Management**: Efficient 2D grid with world-to-grid coordinate conversion.
* **Item Placement**: Place items with real-time preview and validity feedback.
* **Rotation Support**: Rotate items in 90° increments with automatic footprint adjustment.
* **Occupancy Tracking**: Prevent overlapping placements with occupancy validation.
* **Pick Up and Move**: Click a placed item to pick it up and place it somewhere else.
* **Raycasting Integration**: Snap items to grid based on mouse position over ground.
* **Visual Feedback**: Green preview for valid placement, red for invalid.
* **Event System**: Subscribe to placement events for custom logic.
* **Modular Architecture**: Loosely coupled components for easy extension.
* **ScriptableObject Integration**: Define items in the editor without code.

## Project Structure

```
UnityPlacementSystem/
├── Scripts/
│   ├── GridManager.cs              # Core grid system
│   ├── PlaceableItem.cs            # Item definition (ScriptableObject)
│   ├── PlacementPreview.cs         # Visual feedback
│   ├── RotationHandler.cs          # Rotation utilities
│   ├── Placement/                  # PlacementManager, PlacementFactory, PlacementValidator, DraggableItem
│   ├── Input/                      # MouseInputController and the IInputController interface
│   └── ...                         # Inventory, SaveSystem, Progression, Chest and other optional systems
├── Editor/                         # Editor tools that build UI prefabs
├── Documentation/
│   ├── QuickStart.md               # 5-minute setup guide
│   ├── SceneSetupGuide.md          # Detailed scene configuration
│   ├── APIReference.md             # Complete API documentation
│   └── Architecture.md             # System design and extensibility
└── README.md                        # This file
```

## Quick Start

### 1. Import Scripts
Copy the `Scripts` and `Editor` folders into your Unity project's `Assets` folder, and install the packages listed under **Requirements**.

### 2. Set Up Scene
* Create a ground plane with a collider on the `Ground` layer.
* Add `GridManager`, `MouseInputController`, `PlacementValidator`, `PlacementFactory` and `PlacementManager` to an empty GameObject.
* Configure grid dimensions and cell size, and set the `Ground Layer Mask` on `MouseInputController`.

### 3. Create Items
* Right-click in Project: `Create > Placement System > Placeable Item`
* Configure item properties (prefab, size, ID).

### 4. Test
* Start placement with `PlacementManager.BeginPlacement(item)`, for example from a UI button.
* Move your mouse over the ground. Press R to rotate, click to place.

For detailed instructions, see **QuickStart.md**.

## Core Components

| Component | Purpose |
|-----------|---------|
| **GridManager** | Manages grid data, occupancy, and coordinate conversion. |
| **PlacementManager** | Runs the placement flow: start, confirm, cancel, pick up. Fires placement events. |
| **MouseInputController** | Reads mouse and keyboard input and raycasts the cursor onto the ground. |
| **PlacementValidator** | Checks whether an item fits at a grid position (in bounds, not overlapping). |
| **PlacementFactory** | Creates the dragged preview object from a `PlaceableItem`. |
| **PlacementInputHandler** | Optional: lets the player click a placed item to pick it up and move it. |
| **PlaceableItem** | ScriptableObject defining item properties. |
| **PlacementPreview** | Provides visual feedback (green/red materials). |
| **RotationHandler** | Utility functions for rotation calculations. |

The placement components find each other automatically, so you only need to add them to the same scene.

## Usage Example

```csharp
// Start placing an item
PlaceableItem wallItem = Resources.Load<PlaceableItem>("Items/Wall");
PlacementManager placementManager = FindAnyObjectByType<PlacementManager>();
placementManager.BeginPlacement(wallItem);

// Listen to placement events
placementManager.OnItemPlaced += (item) =>
{
    Debug.Log($"Placed {item.ItemId} at {item.GridPosition}");
};

// Cancel the current placement, if any
placementManager.CancelPlacement();
```

## Controls

* **Mouse Move**: Preview follows mouse, snapped to grid.
* **R Key**: Rotate preview by 90°.
* **Left Click**: Place item at preview location, or pick up a placed item (needs `PlacementInputHandler`).
* **Right Click / Escape**: Cancel placement.

## Architecture

The system follows these design principles:

* **Separation of Concerns**: Each component has a single responsibility.
* **Loose Coupling**: Components communicate via events and public methods.
* **Extensibility**: Add custom logic by subscribing to events or extending components.
* **Performance**: Optimized for typical grid sizes (up to 100x100).

See **Architecture.md** for detailed design documentation.

## API Reference

All public methods and properties are documented in **APIReference.md**. Key methods include:

* `GridManager.WorldToGrid()` - Convert world position to grid coordinates.
* `GridManager.IsAreaAvailable()` - Check if an area is available for placement.
* `PlacementManager.BeginPlacement()` - Start placing an item.
* `PlacementManager.CancelPlacement()` - Cancel the current placement.

## Extending the System

### Custom Placement Logic

```csharp
public class PlacementAudioFeedback : MonoBehaviour
{
    [SerializeField] private AudioClip placementSound;

    private void Start()
    {
        PlacementManager placementManager = FindAnyObjectByType<PlacementManager>();
        placementManager.OnItemPlaced += PlaySound;
    }
    
    private void PlaySound(PlacedItem item)
    {
        AudioSource.PlayClipAtPoint(placementSound, item.GameObject.transform.position);
    }
}
```

### Custom Validation

Add your own checks to `PlacementValidator.Validate()`. It runs every frame while an item is dragged, and the preview turns red when it returns a failure:

```csharp
// Inside PlacementValidator.Validate(), before "return ValidationResult.Valid;"
if (!CustomCheck(gridPos))
    return ValidationResult.Fail("Custom rule failed");
```

See **Architecture.md** for more extension examples.

## Performance

* **Grid Lookup**: O(1) for single cell checks.
* **Area Validation**: O(n) where n is the area size.
* **Raycasting**: Single raycast per frame (optimized to ground layer).
* **Memory**: ~10 KB for a 100x100 grid.

## Troubleshooting

**Nothing responds to the mouse or keyboard?**
* Set `Active Input Handling` to **Input System Package (New)** and restart the editor.

**Preview not showing?**
* Ensure ground plane has a collider and is on the `Ground` layer.
* Verify `Ground Layer Mask` in `MouseInputController` includes the `Ground` layer.

**Items placing off-grid?**
* Check prefab pivot point alignment.
* Verify `Grid Origin` matches ground plane position.

**Rotation not working?**
* Ensure `MouseInputController` is active and receiving input.
* Check that R key isn't consumed by another system.

For more troubleshooting, see **SceneSetupGuide.md**.

## Requirements

* Unity 6 (6000.0 or later)
* Packages: **Unity UI** (`com.unity.ugui`, includes TextMeshPro), **Input System** (`com.unity.inputsystem`), **Render Pipelines Core** (`com.unity.render-pipelines.core`)
* `Project Settings > Player > Active Input Handling` set to **Input System Package (New)**

## Changelog

### Unity 6 update
* **Unity 6 support**: `SaveManager` now compiles on every Unity 6 version. The `FindObjectsByType` call it used is only available in newer versions.
* **Removed `PlacementController`, `PlacementUIManager` and `DragTest`**: they were empty, deprecated stubs. `PlacementManager` and its components replace them.
* **Docs updated to the current components**: the guides still described the removed scripts, so following them gave a scene where nothing could be placed.
* **Requirements documented**: listed the required packages and the Input System setting. Without them, a new project gets compile errors or ignores input.
* **Import steps fixed**: copy the `Scripts` and `Editor` folders whole. Copying loose `.cs` files breaks the editor scripts.
* **Removed two deprecation warnings** (`FindObjectOfType`, `DEVELOPMENT_BUILD`), so beginners start with a clean Console.

## License

This system is provided as-is for use in your projects.

## Documentation

* **QuickStart.md** - Get started in 5 minutes.
* **SceneSetupGuide.md** - Detailed scene configuration and setup.
* **APIReference.md** - Complete API documentation with examples.
* **Architecture.md** - System design, data flow, and extensibility guide.
* **MigrationAndSetupGuide.md** - Moving a scene from the old `PlacementController` to the current components.

## Support

For issues or questions, refer to the documentation files or review the inline code comments for detailed explanations of each component's functionality.
