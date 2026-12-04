using System;
using System.Collections.Generic;
using UnityEngine;

public enum SupplyKind { Apple, Banana, Wood }

[Serializable]
public struct OutpostRepairCost
{
    [SerializeField, Min(0)] private int apples;
    [SerializeField, Min(0)] private int bananas;
    [SerializeField, Min(0)] private int wood;

    public int Required(SupplyKind kind) => kind switch
    {
        SupplyKind.Apple => apples,
        SupplyKind.Banana => bananas,
        _ => wood
    };

    public bool IsValid => apples >= 0 && bananas >= 0 && wood >= 0 && (apples > 0 || bananas > 0 || wood > 0);
}

public sealed class ExpeditionResources
{
    public readonly struct FruitDrop
    {
        public readonly int SpawnIndex;
        public readonly SupplyKind Kind;

        public FruitDrop(int spawnIndex, SupplyKind kind)
        {
            SpawnIndex = spawnIndex;
            Kind = kind;
        }
    }

    private readonly int[] supplies = new int[3];
    private readonly HashSet<int> cutTrees = new HashSet<int>();
    private readonly List<FruitDrop> fruitDrops = new List<FruitDrop>();

    public IReadOnlyList<FruitDrop> FruitDrops => fruitDrops;
    public float FruitRefreshIn { get; set; } = -1f;
    public int InventoryRevision { get; private set; }

    public static string NameOf(SupplyKind kind) => kind switch
    {
        SupplyKind.Apple => "苹果",
        SupplyKind.Banana => "香蕉",
        _ => "木材"
    };

    public int Count(SupplyKind kind) => supplies[(int)kind];
    public bool IsTreeCut(int id) => cutTrees.Contains(id);

    public bool TryCutTree(int id)
    {
        if (!cutTrees.Add(id))
        {
            return false;
        }

        Add(SupplyKind.Wood);
        return true;
    }

    public void AddFruitDrop(FruitDrop drop)
    {
        fruitDrops.Add(drop);
    }

    public bool TryCollectFruit(FruitDrop drop)
    {
        if (!fruitDrops.Remove(drop))
        {
            return false;
        }

        Add(drop.Kind);
        return true;
    }

    public bool CanAfford(OutpostRepairCost cost)
    {
        return cost.IsValid && Count(SupplyKind.Apple) >= cost.Required(SupplyKind.Apple)
            && Count(SupplyKind.Banana) >= cost.Required(SupplyKind.Banana)
            && Count(SupplyKind.Wood) >= cost.Required(SupplyKind.Wood);
    }

    public bool TrySpend(OutpostRepairCost cost)
    {
        if (!CanAfford(cost))
        {
            return false;
        }

        supplies[(int)SupplyKind.Apple] -= cost.Required(SupplyKind.Apple);
        supplies[(int)SupplyKind.Banana] -= cost.Required(SupplyKind.Banana);
        supplies[(int)SupplyKind.Wood] -= cost.Required(SupplyKind.Wood);
        InventoryRevision++;
        return true;
    }

    private void Add(SupplyKind kind)
    {
        supplies[(int)kind]++;
        InventoryRevision++;
    }
}
