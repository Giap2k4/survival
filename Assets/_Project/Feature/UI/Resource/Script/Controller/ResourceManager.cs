using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ResourceManager
{
    public static event Action<EnumBase.ResourcesType, int> eventChangeRes;

    /// <summary>
    /// Check có đủ tiền để mua k, nếu đủ hiển thị popup nhận phần thưởng vừa mua
    /// </summary>
    /// <param name="res"></param>
    public static void ResourceUse(PackageReward res)
    {

    }

    public static void ResourceUse(PackageReward[] res)
    {

    }

    public static void ResourcesCollect(List<PackageReward> rewards)
    {
        if (!DataManager.TryCommit(save =>
        {
            foreach (var reward in rewards)
                AddReward(save.Resource, reward);
            return true;
        }))
            return;

        foreach (var reward in rewards)
            eventChangeRes?.Invoke(reward.resType, reward.resId);
        UIManager.instance.OpenFeature(EnumBase.Feature.Resource)
            .GetComponent<ResourceController>().SetData(rewards);
    }

    public static void ResourcesCollect(PackageReward reward)
    {
        if (DataManager.TryCommit(save =>
        {
            AddReward(save.Resource, reward);
            return true;
        }))
            ShowReward(reward);
    }

    internal static void ShowReward(PackageReward reward)
    {
        eventChangeRes?.Invoke(reward.resType, reward.resId);
        UIManager.instance.OpenFeature(EnumBase.Feature.Resource)
            .GetComponent<ResourceController>().SetData(reward);
    }

    internal static void AddReward(ResourceData wallet, PackageReward reward)
    {
        var balance = wallet.resources.FirstOrDefault(item =>
            item.resType == reward.resType && item.resId == reward.resId);
        if (balance == null)
        {
            wallet.resources.Add(CopyReward(reward));
            return;
        }

        balance.resQuantity = checked(balance.resQuantity + reward.resQuantity);
    }

    internal static ResourceData CreateDefault()
    {
        var data = new ResourceData();
        foreach (var item in GameConfig.Resource.GetAll())
            data.resources.Add(CopyReward(item.package));
        return data;
    }

    private static PackageReward CopyReward(PackageReward reward) => new PackageReward
    {
        resType = reward.resType,
        resId = reward.resId,
        resQuantity = reward.resQuantity
    };

    public static int GetQuantityRes(EnumBase.ResourcesType type, int id)
    {
        return DataManager.Current.Resource.resources.First(x => x.resType == type && x.resId == id).resQuantity;
    }
}

[System.Serializable]
public class ResourceData
{
    public List<PackageReward> resources = new List<PackageReward>();
}
