using System;
using UnityEngine;

/// <summary>A condition of a quest: a stat has to reach an amount.</summary>
[Serializable]
public class QuestObjective
{
    [field: SerializeField] public string StatId { get; private set; }
    [field: SerializeField, Min(1)] public int RequiredAmount { get; private set; } = 1;
}
