using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class DataManager : MonoBehaviour
{
    [SerializeField] private GameSave gameSave;
    private static DataManager instance;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "game-save.json");

    public static GameSave Current
    {
        get
        {
            Initialize();
            return instance.gameSave;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance() => instance = null;

    public static void Initialize()
    {
        if (instance != null)
            return;

        new GameObject(nameof(DataManager)).AddComponent<DataManager>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        gameSave = Load();
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static bool TryCommit(Func<GameSave, bool> update)
    {
        var draft = Decode(JsonConvert.SerializeObject(Current));
        if (!update(draft) || !TryWrite(draft))
            return false;

        instance.gameSave = draft;
        return true;
    }

    [ContextMenu("Save Now")]
    private void SaveFromInspector()
    {
        if (Application.isPlaying && instance == this)
            TryWrite(gameSave);
    }

    private static GameSave Load()
    {
        string backup = SavePath + ".bak";
        if (TryRead(SavePath, out var save))
            return save;

        if (TryRead(backup, out save))
        {
            // Restore the primary without replacing the known-good backup.
            Write(save, false);
            return save;
        }

        if (File.Exists(SavePath) || File.Exists(backup))
            throw new InvalidDataException("No valid GameSave. Both save files were preserved.");

        save = new GameSave
        {
            Hero = ReadLegacy("HeroManager", HeroManager.CreateDefault),
            Resource = ReadLegacy("ResourceManager", ResourceManager.CreateDefault),
            SellectLevel = ReadLegacy("SellectLevelManager",
                () => new SellectLevelData { idMap = 1, levelMaxUser = 1, levelCurrent = 1, levelTotal = 20 }),
            SevenDayLogin = ReadLegacy("SevenDayLoginManager", () => new SevenDayLoginData()),
            GrowthFund = ReadLegacy("GrowthFundManager", () => new GrowthFundData { data = { 1 } })
        };

        Write(Decode(JsonConvert.SerializeObject(save)), true);
        return save;
    }

    private static T ReadLegacy<T>(string key, Func<T> createDefault) where T : class
    {
        if (!PlayerPrefs.HasKey(key))
            return createDefault();
        return JsonConvert.DeserializeObject<T>(PlayerPrefs.GetString(key))
            ?? throw new InvalidDataException($"Legacy save '{key}' is empty.");
    }

    private static GameSave Decode(string json)
    {
        var save = JsonConvert.DeserializeObject<GameSave>(json);
        if (save == null || save.Hero?.idHeroOwned == null || save.Resource?.resources == null ||
            save.SellectLevel == null || save.SevenDayLogin == null || save.GrowthFund?.data == null)
            throw new InvalidDataException("Invalid GameSave data.");
        return save;
    }

    private static bool TryRead(string path, out GameSave save)
    {
        save = null;
        if (!File.Exists(path))
            return false;

        try
        {
            save = Decode(File.ReadAllText(path));
            return true;
        }
        catch (Exception error) when (error is IOException || error is JsonException || error is InvalidDataException)
        {
            Debug.LogWarning($"Could not read {path}: {error.Message}");
            return false;
        }
    }

    private static bool TryWrite(GameSave save)
    {
        try
        {
            Write(save, true);
            return true;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                      error is JsonException || error is InvalidDataException || error is NotSupportedException)
        {
            Debug.LogError($"Could not save GameSave: {error.Message}");
            return false;
        }
    }

    private static void Write(GameSave save, bool keepBackup)
    {
        string path = SavePath;
        string temporary = path + ".tmp";
        byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(save, Formatting.Indented));
        Decode(Encoding.UTF8.GetString(bytes));
        Directory.CreateDirectory(Application.persistentDataPath);
        using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }

        if (File.Exists(path))
            File.Replace(temporary, path, keepBackup ? path + ".bak" : null);
        else
            File.Move(temporary, path);
    }
}
