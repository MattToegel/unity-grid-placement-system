using UnityEditor;
using UnityEngine;

/// <summary>
/// Exports the placement system and the QuickStart demo as a .unitypackage
/// at the project root. Run from the menu, or in batch mode with
/// -executeMethod PackageExporter.Export
/// </summary>
public static class PackageExporter
{
    private const string OutputPath = "GridPlacementSystem.unitypackage";

    private static readonly string[] Folders =
    {
        "Assets/Scripts",
        "Assets/Editor",
        "Assets/Documentation",
        "Assets/QuickStart",
        "Assets/Scenes",
    };

    [MenuItem("Tools/Placement System/Export Unity Package")]
    public static void Export()
    {
        // Deprecated in 6000.6, but its replacement isn't available in older Unity 6 versions.
#pragma warning disable CS0618
        AssetDatabase.ExportPackage(Folders, OutputPath, ExportPackageOptions.Recurse);
#pragma warning restore CS0618
        Debug.Log($"[PackageExporter] Exported {OutputPath}");
    }
}
