using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class SkillCollection : GameConfigAsset
{
    public SkillModel dataGroups;

    public SkillModel GetSkillByName(string nameSkill)
    {
        return DataGameConfig.Current.Get<SkillCollection>(nameSkill).dataGroups;
    }
}
