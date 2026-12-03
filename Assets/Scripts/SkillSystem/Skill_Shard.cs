using System;
using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    private SkillObject_Shard currentShard;

    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonateTime = 2f;

    [Header("Moving shard upgrade")]
    [SerializeField] private float shardSpeed = 5f;

    [Header("Multiple cast upgrade")]
    [SerializeField] private int maxCharge = 3;
    [SerializeField] private int currentCharge;
    [SerializeField] private bool isRecharging;

    protected override void Awake()
    {
        base.Awake();
        currentCharge = maxCharge;
    }
    public override void TryUseSkill()
    {
        if (CanUseSkill() == false)
            return;

        if (Unlocked(SkillUpgradeType.Shard))
            HandleShardRegular();

        if(Unlocked(SkillUpgradeType.Shard_MoveToEnemy))
            HandleShardMoving();

        if(Unlocked(SkillUpgradeType.Shard_MultiCast))
            HandleShardMultiCast();
    }

    public void HandleShardMultiCast()
    {
        if(currentCharge <= 0)
            return;

        CreateShard();
        currentShard.MoveTowardsClosestTarget(shardSpeed);
        currentCharge--;

        if(isRecharging == false)
            StartCoroutine(ShardRecharingCo());
    }

    private IEnumerator ShardRecharingCo()
    {
        isRecharging = true;

        while(currentCharge < maxCharge)
        {
            yield return new WaitForSeconds(cooldown);
            currentCharge++;
        }

        isRecharging = false;

    }


    private void HandleShardMoving()
    {
        CreateShard();
        currentShard.MoveTowardsClosestTarget(shardSpeed);
        SetSkillCooldown();
    }

    private void HandleShardRegular()
    {
        CreateShard();
        SetSkillCooldown();
    }

    public void CreateShard()
    {
       GameObject shard = Instantiate(shardPrefab,transform.position, Quaternion.identity);
        currentShard = shard.GetComponent<SkillObject_Shard>();
        currentShard.SetupShard(detonateTime);
    }
}
   

