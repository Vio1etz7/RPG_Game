using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    private SkillObject_Shard currentShard;
    private Entity_Health playerHealth;

    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonateTime = 2f;

    [Header("Moving shard upgrade")]
    [SerializeField] private float shardSpeed = 5f;

    [Header("Multiple cast upgrade")]
    [SerializeField] private int maxCharge = 3;
    [SerializeField] private int currentCharge;
    [SerializeField] private bool isRecharging;

    [Header("Teleport shard upgrade")]
    [SerializeField] private float shardExistDuration = 10f;

    [Header("Health rewind shard upgrade")]
    [SerializeField] private float savedHealthPercent;

    protected override void Awake()
    {
        base.Awake();
        currentCharge = maxCharge;
        playerHealth = GetComponentInParent<Entity_Health>();
    }
    public override void TryUseSkill()
    {
        if (CanUseSkill() == false)
            return;

        if (Unlocked(SkillUpgradeType.Shard))
            HandleShardRegular();

        if (Unlocked(SkillUpgradeType.Shard_MoveToEnemy))
            HandleShardMoving();

        if (Unlocked(SkillUpgradeType.Shard_MultiCast))
            HandleShardMultiCast();

        if (Unlocked(SkillUpgradeType.Shard_Teleport))
            HandleShardTeleport();

        if (Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
            HandleHealthRewind();
    }

    private void HandleHealthRewind()
    {
        if (currentShard == null)
        {
            CreateShard();
            savedHealthPercent = playerHealth.GetHealthPercent();
        }
        else
        {
            SwapPlayerAndShard();
            playerHealth.SetHealthToPercent(savedHealthPercent);
            SetSkillCooldown();
        }
    }

    private void HandleShardTeleport()
    {
        if (currentShard == null)
        {
            CreateShard();
        }
        else
        {
            SwapPlayerAndShard();
            SetSkillCooldown();
        }
    }

    private void SwapPlayerAndShard()
    {
        Vector3 shardPosition = currentShard.transform.position;
        Vector3 playerPosition = player.transform.position;

        currentShard.transform.position = playerPosition;
        currentShard.Explode(); // 在交换位置后立即触发碎片的爆炸效果，避免在这shardExistDuration段时间内玩家一直和碎片交换位置

        player.TeleportPlayer(shardPosition);
    }

    public void HandleShardMultiCast()
    {
        if (currentCharge <= 0)
            return;

        CreateShard();
        currentShard.MoveTowardsClosestTarget(shardSpeed);
        currentCharge--;

        if (isRecharging == false)
            StartCoroutine(ShardRecharingCo());
    }

    private IEnumerator ShardRecharingCo()
    {
        isRecharging = true;

        while (currentCharge < maxCharge)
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
        float detonateTime = GetDetonateTime();

        GameObject shard = Instantiate(shardPrefab, transform.position, Quaternion.identity);
        currentShard = shard.GetComponent<SkillObject_Shard>();
        currentShard.SetupShard(detonateTime);

        if (upgradeType == SkillUpgradeType.Shard_Teleport || upgradeType == SkillUpgradeType.Shard_TeleportHpRewind)
            currentShard.OnExplode += ForceCooldown;
    }

    public float GetDetonateTime()
    {
        if (upgradeType == SkillUpgradeType.Shard_Teleport || upgradeType == SkillUpgradeType.Shard_TeleportHpRewind)
            return shardExistDuration;

        return detonateTime;
    }

    private void ForceCooldown()
    {
        if (OnCooldown() == false)
        {
            SetSkillCooldown();
            currentShard.OnExplode -= ForceCooldown;
        }
    }
}


