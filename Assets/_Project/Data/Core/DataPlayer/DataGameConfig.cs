using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DataGameConfig : ScriptableObject
{
    public const string ResourcePath = "DataGameConfig";
    [SerializeField] private GameConfigAsset[] assets = Array.Empty<GameConfigAsset>();
    private static DataGameConfig current;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache() => current = null;

    public static DataGameConfig Current
    {
        get
        {
            if (current == null)
                current = Resources.Load<DataGameConfig>(ResourcePath);
            if (current == null)
                throw new InvalidOperationException("DataGameConfig is missing. Run Tools/CSV/Import All.");
            return current;
        }
    }

    public T Get<T>(string assetName = null) where T : GameConfigAsset
    {
        T result = null;
        foreach (var asset in assets)
        {
            if (!(asset is T match) || match.GetType() != typeof(T) ||
                (assetName != null && match.name != assetName))
                continue;

            if (result != null)
                throw new InvalidOperationException($"Multiple configs match {typeof(T).Name}/{assetName}. Specify the asset name.");
            result = match;
        }

        if (result == null)
            throw new InvalidOperationException($"Missing config {typeof(T).Name}/{assetName}. Rebuild DataGameConfig.");
        return result;
    }
}
