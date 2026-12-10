using System;
using UnityEngine;

public sealed class SpriteCatalog : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public string key;
        public Sprite sprite;
    }

    [SerializeField] private Entry[] entries = Array.Empty<Entry>();
    private static SpriteCatalog instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache() => instance = null;

    public static Sprite Load(string key)
    {
        if (instance == null)
            instance = Resources.Load<SpriteCatalog>(nameof(SpriteCatalog));

        if (instance != null)
            foreach (var entry in instance.entries)
                if (entry.key == key)
                    return entry.sprite;

        return Resources.Load<Sprite>(key);
    }
}
