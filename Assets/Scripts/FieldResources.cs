using System.Collections.Generic;
using UnityEngine;

public sealed class FieldResources : MonoBehaviour
{
    [SerializeField] private ExplorationInteractions interactions;
    [SerializeField] private Transform[] fruitSpawnPoints;
    [SerializeField] private Sprite apple;
    [SerializeField] private Sprite banana;
    [SerializeField, Min(1)] private int fruitPerKind = 12;
    [SerializeField, Min(1f)] private float refreshInterval = 14f;

    private readonly List<int> availablePoints = new List<int>();
    private readonly HashSet<int> occupiedPoints = new HashSet<int>();
    private ExpeditionResources resources;

    private void Start()
    {
        resources = ExpeditionSurvival.Current.Resources;
        foreach (var drop in resources.FruitDrops)
        {
            Spawn(drop);
        }

        if (resources.FruitRefreshIn < 0f)
        {
            Replenish();
        }
    }

    private void Update()
    {
        if (!interactions.CanInteract)
        {
            return;
        }

        resources.FruitRefreshIn -= Time.deltaTime;
        if (resources.FruitRefreshIn <= 0f)
        {
            Replenish();
        }
    }

    private void Replenish()
    {
        resources.FruitRefreshIn = refreshInterval;
        occupiedPoints.Clear();
        int apples = 0;
        int bananas = 0;
        foreach (var drop in resources.FruitDrops)
        {
            occupiedPoints.Add(drop.SpawnIndex);
            if (drop.Kind == SupplyKind.Apple) apples++;
            else bananas++;
        }

        if (apples >= fruitPerKind && bananas >= fruitPerKind)
        {
            return;
        }

        availablePoints.Clear();
        Vector2 playerPosition = interactions.Position;
        for (int i = 0; i < fruitSpawnPoints.Length; i++)
        {
            Vector2 position = fruitSpawnPoints[i].position;
            if (!occupiedPoints.Contains(i) && (position - playerPosition).sqrMagnitude > 4f)
            {
                availablePoints.Add(i);
            }
        }

        AddMissing(SupplyKind.Apple, fruitPerKind - apples);
        AddMissing(SupplyKind.Banana, fruitPerKind - bananas);
        interactions.RefreshMinimap();
    }

    private void AddMissing(SupplyKind kind, int count)
    {
        for (int i = 0; i < count && availablePoints.Count > 0; i++)
        {
            int choice = Random.Range(0, availablePoints.Count);
            var drop = new ExpeditionResources.FruitDrop(availablePoints[choice], kind);
            availablePoints.RemoveAt(choice);
            resources.AddFruitDrop(drop);
            Spawn(drop);
        }
    }

    private void Spawn(ExpeditionResources.FruitDrop drop)
    {
        var node = new GameObject(ExpeditionResources.NameOf(drop.Kind), typeof(SpriteRenderer), typeof(GatherableFruit));
        node.transform.SetParent(transform, false);
        node.transform.position = fruitSpawnPoints[drop.SpawnIndex].position;
        node.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        var renderer = node.GetComponent<SpriteRenderer>();
        renderer.sprite = drop.Kind == SupplyKind.Apple ? apple : banana;
        renderer.sortingOrder = 7;
        var pickup = node.GetComponent<GatherableFruit>();
        pickup.Initialize(drop);
        interactions.RegisterPickup(pickup);
    }
}
