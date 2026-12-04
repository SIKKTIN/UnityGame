using System;
using UnityEngine;

[RequireComponent(typeof(TopDownPlayer))]
public sealed class ExplorationSurvivalController : MonoBehaviour
{
    [SerializeField] private OutpostSite[] outposts;
    [SerializeField] private EnvironmentalHazard[] hazards = Array.Empty<EnvironmentalHazard>();
    [SerializeField, Min(0f)] private float breathPerSecond = 0.5f;
    [SerializeField, Min(0f)] private float respiratorWearPerSecond = 0.7f;
    [SerializeField, Min(0f)] private float armorWearPerSecond = 0.8f;
    [SerializeField, Min(0f)] private float healthLossPerSecond = 4f;
    [SerializeField, Min(0f)] private float staminaUsePerSecond = 4f;
    [SerializeField, Min(0f)] private float staminaRecoveryPerSecond = 8f;

    private TopDownPlayer player;
    private Rigidbody2D body;
    private Vector2 previousPosition;

    public int OutpostCount => outposts.Length;

    private void Awake()
    {
        player = GetComponent<TopDownPlayer>();
        body = GetComponent<Rigidbody2D>();
        previousPosition = body.position;
    }

    private void OnEnable()
    {
        foreach (var outpost in outposts)
        {
            outpost.Repaired += CheckForVictory;
        }
        CheckForVictory();
    }

    private void OnDisable()
    {
        foreach (var outpost in outposts)
        {
            outpost.Repaired -= CheckForVictory;
        }
    }

    private void FixedUpdate()
    {
        var survival = ExpeditionSurvival.Current;
        if (player.IsReturning || survival.IsFinished)
        {
            return;
        }

        Vector2 position = body.position;
        bool moved = (position - previousPosition).sqrMagnitude > 0.000001f;
        previousPosition = position;
        float staminaChange = moved ? -staminaUsePerSecond : staminaRecoveryPerSecond;
        float seconds = Time.fixedDeltaTime;
        survival.Advance(seconds, breathPerSecond, respiratorWearPerSecond,
            armorWearPerSecond, healthLossPerSecond, GetProtectingOutpost() != null, staminaChange);
        foreach (var hazard in hazards)
        {
            hazard.ExposeAt(position, seconds, survival);
        }
    }

    public OutpostSite GetProtectingOutpost()
    {
        foreach (var outpost in outposts)
        {
            if (outpost.ProtectsArmorAt(body.position))
            {
                return outpost;
            }
        }
        return null;
    }

    private void CheckForVictory()
    {
        if (outposts.Length == 0)
        {
            return;
        }

        foreach (var outpost in outposts)
        {
            if (!outpost.IsOperational)
            {
                return;
            }
        }
        ExpeditionSurvival.Current.CompleteExpedition();
    }
}
