using System.Collections.Generic;

public static class HeroManager
{
    public static void SelectHero(int idHero) => DataManager.TryCommit(save =>
    {
        save.Hero.idHeroSelected = idHero;
        return true;
    });

    public static int SelectedHero() => DataManager.Current.Hero.idHeroSelected;

    public static void AddHero(int idHero) => DataManager.TryCommit(save =>
    {
        if (save.Hero.idHeroOwned.ContainsKey(idHero))
            return false;
        save.Hero.idHeroOwned.Add(idHero, 1);
        return true;
    });

    public static Dictionary<int, int> ListHeroOwned() => DataManager.Current.Hero.idHeroOwned;

    internal static HeroData CreateDefault()
    {
        var data = new HeroData();
        foreach (var item in GameConfig.Resource.GetAll())
        {
            if (item.package.resType != EnumBase.ResourcesType.Hero ||
                data.idHeroOwned.ContainsKey(item.package.resId))
                continue;
            data.idHeroOwned.Add(item.package.resId, 1);
            data.idHeroSelected = item.package.resId;
        }
        return data;
    }
}

[System.Serializable]
public class HeroData
{
    public int idHeroSelected;

    // id, level
    public Dictionary<int, int> idHeroOwned = new Dictionary<int, int>();
}
