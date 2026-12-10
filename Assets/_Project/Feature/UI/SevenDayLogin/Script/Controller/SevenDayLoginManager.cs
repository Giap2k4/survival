using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SevenDayLoginManager
{
    public static int GetSevenDayProgress() => DataManager.Current.SevenDayLogin.sevenDayProgress;
    public static long GetTimeLast() => DataManager.Current.SevenDayLogin.timeLastCollected;

    public static bool TryClaimReward(int day, PackageReward reward)
    {
        if (!DataManager.TryCommit(save =>
        {
            if (day != save.SevenDayLogin.sevenDayProgress + 1)
                return false;
            ResourceManager.AddReward(save.Resource, reward);
            save.SevenDayLogin.sevenDayProgress = day;
            return true;
        }))
            return false;

        ResourceManager.ShowReward(reward);
        return true;
    }
}

[System.Serializable]
public class SevenDayLoginData
{
    public int sevenDayProgress; // lưu tiến độ nhận thưởng
    public long timeLastCollected;
}
