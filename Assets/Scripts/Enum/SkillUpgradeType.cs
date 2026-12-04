public enum SkillUpgradeType
{
    None,

    // -------Dash Tree-------
    Dash, //dash 来避免伤害
    Dash_CloneOnStart,  //在dash前创建克隆体
    Dash_CloneOnStartAndArrival, //在dash开始和结束时创建克隆体
    Dash_ShardOnStart,  // 在dash开始时创建一个shard
    Dash_ShardOnStartAndArrival, // 在dash开始和结束时创建一个shard

    //------Shard Tree-------
    Shard,  //碎片在碰到敌人或时间到了爆炸
    Shard_MoveToEnemy, //碎片会移动到最近的敌人
    Shard_MultiCast, // 碎片可充能，最多N次
    Shard_Teleport, // 你可以与最后生成的碎片交换位置
    Shard_TeleportHpRewind  // 当你与最后生成的碎片交换位置时，你的生命值会恢复为生成碎片时的生命值（艾克R    ）
}
