using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class DataGameConfigImporter
{
    private const string CatalogPath = "Assets/_Project/Data/Resources/DataGameConfig.asset";

    [MenuItem("Tools/CSV/Rebuild DataGameConfig")]
    public static void Rebuild()
    {
        var assets = AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .SelectMany(AssetDatabase.LoadAllAssetsAtPath)
            .OfType<GameConfigAsset>()
            .Distinct()
            .OrderBy(asset => AssetDatabase.GetAssetPath(asset), StringComparer.Ordinal)
            .ThenBy(asset => asset.name, StringComparer.Ordinal)
            .ToArray();

        var duplicate = assets.GroupBy(asset => (asset.GetType(), asset.name))
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate != null)
            throw new InvalidOperationException($"Config trùng {duplicate.Key}: {string.Join(", ", duplicate.Select(asset => AssetDatabase.GetAssetPath(asset)))}");

        var catalog = AssetDatabase.LoadAssetAtPath<DataGameConfig>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<DataGameConfig>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        var serialized = new SerializedObject(catalog);
        var entries = serialized.FindProperty("assets");
        entries.arraySize = assets.Length;
        for (int i = 0; i < assets.Length; i++)
            entries.GetArrayElementAtIndex(i).objectReferenceValue = assets[i];

        serialized.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log($"DataGameConfig: {assets.Length} config assets.");
    }
}
