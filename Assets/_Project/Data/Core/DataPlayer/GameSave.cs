using System;

[Serializable]
public sealed class GameSave
{
    public const int CurrentVersion = 1;
    public int schemaVersion = CurrentVersion;
    public HeroData Hero = new HeroData();
    public ResourceData Resource = new ResourceData();
    public SellectLevelData SellectLevel = new SellectLevelData();
    public SevenDayLoginData SevenDayLogin = new SevenDayLoginData();
    public GrowthFundData GrowthFund = new GrowthFundData();
}
