using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ExpeditionSurvival
{
    public enum Condition { Intact, SlightlyDamaged, Broken }
    public enum DefeatCause { None, NoBreath, NoHealth }

    public const float Maximum = 100f;
    public const float ArmorGraceSeconds = 60f;
    public const float FatigueThreshold = 20f;

    private readonly HashSet<string> repairedOutposts = new HashSet<string>();
    private readonly float[] ailmentSeconds = new float[(int)EnvironmentalAilment.Nausea + 1];

    public static ExpeditionSurvival Current { get; private set; } = new ExpeditionSurvival();

    public float Breath { get; private set; } = Maximum;
    public float RespiratorDurability { get; private set; } = Maximum;
    public float ArmorDurability { get; private set; } = Maximum;
    public float Health { get; private set; } = Maximum;
    public float Stamina { get; private set; } = Maximum;
    public float ArmorGraceRemaining { get; private set; } = ArmorGraceSeconds;
    public bool ArmorEquipped { get; private set; } = true;
    public ExpeditionResources Resources { get; } = new ExpeditionResources();
    public ExpeditionMedicinePouch MedicinePouch { get; } = new ExpeditionMedicinePouch();
    public DefeatCause Defeat { get; private set; }
    public bool IsVictorious { get; private set; }
    public bool IsFinished => IsVictorious || Defeat != DefeatCause.None;
    public Condition RespiratorCondition => GetCondition(RespiratorDurability);
    public Condition ArmorCondition => GetCondition(ArmorDurability);
    public bool NeedsRepair => Breath < Maximum || RespiratorDurability < Maximum || ArmorDurability < Maximum;
    public bool IsBleedingSuppressed => ArmorEquipped && MedicinePouch.EffectRemaining(MedicineKind.Hemostatic) > 0f;
    public bool IsEmergencyActive => MedicinePouch.EffectRemaining(MedicineKind.Emergency) > 0f;
    public bool IsInteractionImpaired => HasAilment(EnvironmentalAilment.Stun) || HasAilment(EnvironmentalAilment.Nausea);
    public bool IsFatigued => Stamina < FatigueThreshold;
    public float MovementMultiplier
    {
        get
        {
            if (HasAilment(EnvironmentalAilment.Stun))
            {
                return 0f;
            }

            float speed = Mathf.Lerp(0.65f, 1f, Stamina / FatigueThreshold);
            if (HasAilment(EnvironmentalAilment.Headache))
            {
                speed *= 0.7f;
            }
            if (HasAilment(EnvironmentalAilment.Nausea))
            {
                speed *= 0.8f;
            }
            return speed;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void StartNewExpedition()
    {
        Current = new ExpeditionSurvival();
    }

    public void Advance(float seconds, float breathUse, float respiratorWear, float armorWear, float healthLoss,
        bool armorProtected, float staminaChangePerSecond = 0f)
    {
        if (IsFinished || seconds <= 0f)
        {
            return;
        }

        if (IsEmergencyActive)
        {
            float protectedTime = Mathf.Min(seconds, MedicinePouch.EffectRemaining(MedicineKind.Emergency));
            MedicinePouch.AdvanceEffects(protectedTime);
            seconds -= protectedTime;
            if (seconds <= 0f)
            {
                return;
            }
        }

        float timeUntilArmorBreaks = TimeUntilEmpty(ArmorDurability, armorWear);
        float timeUntilDamage = !ArmorEquipped ? 0f : timeUntilArmorBreaks + ArmorGraceRemaining;
        if (armorProtected)
        {
            timeUntilDamage = float.PositiveInfinity;
        }
        if (IsBleedingSuppressed)
        {
            timeUntilDamage = Mathf.Max(timeUntilDamage, MedicinePouch.EffectRemaining(MedicineKind.Hemostatic));
        }
        float timeUntilNoBreath = TimeUntilEmpty(Breath, breathUse);
        float timeUntilNoHealth = timeUntilDamage + TimeUntilEmpty(Health, healthLoss);
        float elapsed = Mathf.Min(seconds, Mathf.Min(timeUntilNoBreath, timeUntilNoHealth));

        Breath = Mathf.Max(0f, Breath - breathUse * elapsed);
        RespiratorDurability = Mathf.Max(0f, RespiratorDurability - respiratorWear * elapsed);
        Stamina = Mathf.Clamp(Stamina + staminaChangePerSecond * elapsed, 0f, Maximum);
        if (ArmorEquipped && !armorProtected)
        {
            ArmorDurability = Mathf.Max(0f, ArmorDurability - armorWear * elapsed);
            float timeSpentBroken = Mathf.Max(0f, elapsed - timeUntilArmorBreaks);
            ArmorGraceRemaining = Mathf.Max(0f, ArmorGraceRemaining - timeSpentBroken);
        }
        Health = Mathf.Max(0f, Health - healthLoss * Mathf.Max(0f, elapsed - timeUntilDamage));
        MedicinePouch.AdvanceEffects(elapsed);
        for (int i = 0; i < ailmentSeconds.Length; i++)
        {
            ailmentSeconds[i] = Mathf.Max(0f, ailmentSeconds[i] - elapsed);
        }

        if (seconds >= timeUntilNoBreath && timeUntilNoBreath <= timeUntilNoHealth)
        {
            Breath = 0f;
            Defeat = DefeatCause.NoBreath;
        }
        else if (seconds >= timeUntilNoHealth)
        {
            Health = 0f;
            Defeat = DefeatCause.NoHealth;
        }
    }

    public bool TryUseMedicine(int slot)
    {
        if (IsFinished || !MedicinePouch.TryUse(slot, out var kind))
        {
            return false;
        }

        switch (kind)
        {
            case MedicineKind.Stimulant:
                Stamina = Maximum;
                break;
            case MedicineKind.Painkiller:
                ClearAilments();
                break;
            case MedicineKind.Emergency:
                Stamina = Maximum;
                RepairEquipment();
                ClearAilments();
                break;
        }
        return true;
    }

    public bool HasAilment(EnvironmentalAilment kind) => ailmentSeconds[(int)kind] > 0f;

    public bool TryApplyAilment(EnvironmentalAilment kind, float duration)
    {
        if (duration <= 0f || IsFinished || IsEmergencyActive || MedicinePouch.EffectRemaining(MedicineKind.Painkiller) > 0f)
        {
            return false;
        }

        int index = (int)kind;
        ailmentSeconds[index] = Mathf.Max(ailmentSeconds[index], duration);
        return true;
    }

    public void ClearFieldEffects()
    {
        MedicinePouch.ClearEffects();
        ClearAilments();
    }

    private void ClearAilments() => Array.Clear(ailmentSeconds, 0, ailmentSeconds.Length);

    public void RepairEquipment()
    {
        Breath = Maximum;
        RespiratorDurability = Maximum;
        ArmorDurability = Maximum;
        ArmorGraceRemaining = ArmorGraceSeconds;
    }

    public void ToggleArmor()
    {
        ArmorEquipped = !ArmorEquipped;
    }

    public bool IsOutpostRepaired(string outpostId)
    {
        return repairedOutposts.Contains(outpostId);
    }

    public bool TryRepairOutpost(string outpostId, OutpostRepairCost cost)
    {
        if (IsFinished || string.IsNullOrEmpty(outpostId) || repairedOutposts.Contains(outpostId)
            || !Resources.TrySpend(cost))
        {
            return false;
        }

        repairedOutposts.Add(outpostId);
        return true;
    }

    public void CompleteExpedition()
    {
        if (!IsFinished)
        {
            IsVictorious = true;
        }
    }

    private static float TimeUntilEmpty(float amount, float rate)
    {
        if (amount <= 0f)
        {
            return 0f;
        }
        return rate > 0f ? amount / rate : float.PositiveInfinity;
    }

    private static Condition GetCondition(float durability)
    {
        if (durability <= 0f)
        {
            return Condition.Broken;
        }
        return durability <= Maximum * 0.5f ? Condition.SlightlyDamaged : Condition.Intact;
    }
}
