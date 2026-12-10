using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenMainController : FeatureBaseController
{
    #region Cấu hình
    [SerializeField]
    protected TextMeshProUGUI txtEnery;

    [SerializeField]
    protected TextMeshProUGUI txtDiamond;

    [SerializeField]
    protected TextMeshProUGUI txtGold;
    #endregion

    // xử lý noti ở các btn feature khác
    protected override void Start()
    {
        SetDataItem();
    }

    protected void SetDataItem()
    {
        var enery = ResourceManager.GetQuantityRes(EnumBase.ResourcesType.Money, 3);
        txtEnery.text = enery.ToString() + "/150";

        var diamond = ResourceManager.GetQuantityRes(EnumBase.ResourcesType.Money, 2);
        txtDiamond.text = diamond.ToString();

        var gold = ResourceManager.GetQuantityRes(EnumBase.ResourcesType.Money, 1);
        txtGold.text = gold.ToString();
    }

}
