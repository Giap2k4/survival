using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GrowthFundManager
{
    /// <summary>
    /// return TRUE: đã claim
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public static bool CheckClaimed(int id)
    {
        return DataManager.Current.GrowthFund.data.Contains(id);
    }

    public static bool TryClaimReward(int level, PackageReward reward)
    {
        if (!DataManager.TryCommit(save =>
        {
            if (level > save.SellectLevel.levelMaxUser || save.GrowthFund.data.Contains(level))
                return false;
            save.GrowthFund.data.Add(level);
            ResourceManager.AddReward(save.Resource, reward);
            return true;
        }))
            return false;

        ResourceManager.ShowReward(reward);
        return true;
    }
}

[System.Serializable]
public class GrowthFundData
{
    public List<int> data = new List<int>();// các level đã claim
}
