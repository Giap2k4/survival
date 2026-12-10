using System;
using System.Linq;
using UnityEngine;

[Serializable]
public class HeroCollection : GameConfigAsset
{
    public HeroModel[] dataGroups;

    public HeroModel[] GetAll()
    {
        return dataGroups;
    }

    public Sprite GetAvatar(int id) => dataGroups.FirstOrDefault(hero => hero.id == id)?.avatar;

    public HeroModel GetHeroById(int id) => dataGroups.First(x => x.id == id);
}
