using System;

[Serializable]
public sealed class GameSave
{
    public HeroData Hero = new HeroData();
    public ResourceData Resource = new ResourceData();
    public SellectLevelData SellectLevel = new SellectLevelData();
    public SevenDayLoginData SevenDayLogin = new SevenDayLoginData();
    public GrowthFundData GrowthFund = new GrowthFundData();
}
