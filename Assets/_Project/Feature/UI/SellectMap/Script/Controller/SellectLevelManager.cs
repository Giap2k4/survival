using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SellectLevelManager
{
    public static int GetLevelMaxUser() => DataManager.Current.SellectLevel.levelMaxUser;
    public static int GetLevelCurrent() => DataManager.Current.SellectLevel.levelCurrent;
    public static int GetIdMap() => DataManager.Current.SellectLevel.idMap;
    public static int GetLevelTotal() => DataManager.Current.SellectLevel.levelTotal;
    public static void SetLevelCurrent(int level)
    {
        DataManager.TryCommit(save =>
        {
            save.SellectLevel.levelCurrent = level;
            return true;
        });
    }

    /// <summary>
    /// Set level mà user đã đạt đến
    /// </summary>
    /// <param name="level"></param>
    public static void SetLevelMaxUser(int level)
    {
        DataManager.TryCommit(save =>
        {
            save.SellectLevel.levelMaxUser = level;
            return true;
        });
    }

    public static void SetIdMap(int id)
    {
        DataManager.TryCommit(save =>
        {
            save.SellectLevel.idMap = id;
            return true;
        });
    }

    public static string GetNameMap(int idMap)
    {
        return GameConfig.SellectMap.GetById(idMap).nameMap;
    }
}

[System.Serializable]
public class SellectLevelData
{
    public int idMap;
    public int levelMaxUser;
    public int levelCurrent;
    public int levelTotal;
}
