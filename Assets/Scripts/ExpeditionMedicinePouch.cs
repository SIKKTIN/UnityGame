using System;
using UnityEngine;

public enum MedicineKind { None, Hemostatic, Painkiller, Stimulant, Emergency }

public sealed class ExpeditionMedicinePouch
{
    public const int Capacity = 3;

    private readonly MedicineKind[] contents = new MedicineKind[Capacity];
    private readonly bool[] used = new bool[Capacity];
    private readonly float[] effectSeconds = new float[(int)MedicineKind.Emergency + 1];

    public int Remaining { get; private set; }

    public MedicineKind KindAt(int slot) => contents[slot];
    public bool WasUsed(int slot) => used[slot];
    public float EffectRemaining(MedicineKind kind) => effectSeconds[(int)kind];

    public static string NameOf(MedicineKind kind) => kind switch
    {
        MedicineKind.Hemostatic => "止血剂",
        MedicineKind.Painkiller => "止痛剂",
        MedicineKind.Stimulant => "体力针",
        MedicineKind.Emergency => "极限应急药剂",
        _ => "空位"
    };

    public static string DescriptionOf(MedicineKind kind) => kind switch
    {
        MedicineKind.Hemostatic => "止住破甲掉血",
        MedicineKind.Painkiller => "清除环境异常",
        MedicineKind.Stimulant => "恢复全部体力",
        MedicineKind.Emergency => "保持满状态",
        _ => "在药剂台装填"
    };

    public static int DurationOf(MedicineKind kind) => kind switch
    {
        MedicineKind.Hemostatic => 12,
        MedicineKind.Painkiller => 15,
        MedicineKind.Emergency => 60,
        _ => 0
    };

    public bool CanUse(int slot)
    {
        return slot >= 0 && slot < Capacity && !used[slot] && contents[slot] != MedicineKind.None
            && EffectRemaining(contents[slot]) <= 0f;
    }

    internal void Fill(int slot, MedicineKind kind)
    {
        if (contents[slot] != MedicineKind.None && !used[slot])
        {
            Remaining--;
        }

        contents[slot] = kind;
        used[slot] = false;
        if (kind != MedicineKind.None)
        {
            Remaining++;
        }
    }

    internal bool TryUse(int slot, out MedicineKind kind)
    {
        kind = MedicineKind.None;
        if (!CanUse(slot))
        {
            return false;
        }

        kind = contents[slot];
        used[slot] = true;
        Remaining--;
        effectSeconds[(int)kind] = DurationOf(kind);
        return true;
    }

    internal void AdvanceEffects(float elapsed)
    {
        for (int i = 1; i < effectSeconds.Length; i++)
        {
            effectSeconds[i] = Mathf.Max(0f, effectSeconds[i] - elapsed);
        }
    }

    internal void ClearEffects() => Array.Clear(effectSeconds, 0, effectSeconds.Length);
}
