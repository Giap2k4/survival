public static class GameConfig
{
    public static HeroCollection Hero => DataGameConfig.Current.Get<HeroCollection>();
    public static ResourceCollection Resource => DataGameConfig.Current.Get<ResourceCollection>();
    public static StatsCollection Stats => DataGameConfig.Current.Get<StatsCollection>();
    public static SpawnEnemyCollection SpawnEnemy => DataGameConfig.Current.Get<SpawnEnemyCollection>();
    public static EnemyCollection Enemy => DataGameConfig.Current.Get<EnemyCollection>();
    public static SkillCollection Skill => DataGameConfig.Current.Get<SkillCollection>();
    public static FormulaExpBattleCollection FormulaExpBattle => DataGameConfig.Current.Get<FormulaExpBattleCollection>();
    public static ExpBattleCollection ExpBattle => DataGameConfig.Current.Get<ExpBattleCollection>();
    public static SkillInfoCollection SkillInfo => DataGameConfig.Current.Get<SkillInfoCollection>();
    public static RewardCollection Reward => DataGameConfig.Current.Get<RewardCollection>();
    public static SellectMapCollection SellectMap => DataGameConfig.Current.Get<SellectMapCollection>();
    public static EquipmentCollection Equipment => DataGameConfig.Current.Get<EquipmentCollection>();
    public static GrowthFundCollection GrowthFund => DataGameConfig.Current.Get<GrowthFundCollection>();
    public static SevenDayLoginCollection SevenDayLogin => DataGameConfig.Current.Get<SevenDayLoginCollection>();
}
