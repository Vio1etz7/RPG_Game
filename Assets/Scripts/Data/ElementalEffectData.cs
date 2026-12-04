using JetBrains.Annotations;
using System;
using UnityEngine;

[Serializable]
public class ElementalEffectData 
{
    public float chillDuration;
    public float chillSlowMultiplier;

    public float burnDuration;
    public float totalBurnDamage;

    public float shockDuration;
    public float shockDamage;
    public float shockCharge;

    public ElementalEffectData(Entity_Stats entityStats,DamageScaleData scaleData)
    {
        chillDuration = scaleData.chillDuration;
        chillSlowMultiplier = scaleData.chillSlowMultiplier;

        burnDuration = scaleData.burnDuration;
        totalBurnDamage =entityStats.offense.fireDamage.GetValue() * scaleData.burnDamageScale;

        shockDuration = scaleData.shockDuration;
        shockDamage = entityStats.offense.lightningDamage.GetValue() * scaleData.shockDamgeScale;
        shockCharge = scaleData.shockCharge;

    }
}
