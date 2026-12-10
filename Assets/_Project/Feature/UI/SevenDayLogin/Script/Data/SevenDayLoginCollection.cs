using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SevenDayLoginCollection : GameConfigAsset
{
    public SevenDayLoginModel[] dataGroups;

    public SevenDayLoginModel[] GetAll() => dataGroups;
}
