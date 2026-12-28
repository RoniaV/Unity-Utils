using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Keeps count of stats reported by the game and raises an event when a quest has all its objectives met.</summary>
public class QuestManager : Singleton<QuestManager>
{
    public event Action<QuestDefinition> QuestProgressed;
    public event Action<QuestDefinition> QuestCompleted;

    [Tooltip("Quests that are tracked from the start. Others can be added with StartQuest.")]
    [SerializeField] List<QuestDefinition> startingQuests = new List<QuestDefinition>();

    private readonly Dictionary<string, int> stats = new Dictionary<string, int>();
    private readonly List<QuestDefinition> activeQuests = new List<QuestDefinition>();
    private readonly HashSet<QuestDefinition> completedQuests = new HashSet<QuestDefinition>();


    protected override void Awake()
    {
        base.Awake();

        // A duplicate has already been destroyed by the base class
        if (I != this)
            return;

        foreach (QuestDefinition quest in startingQuests)
            StartQuest(quest);
    }

    /// <summary>Starts tracking a quest. If its objectives are already met by the current stats, it completes right away.</summary>
    public void StartQuest(QuestDefinition quest)
    {
        if (quest == null || activeQuests.Contains(quest) || completedQuests.Contains(quest))
            return;

        activeQuests.Add(quest);
        CheckQuest(quest);
    }

    /// <summary>Adds an amount to a stat, e.g. "enemies.killed" + 1.</summary>
    public void Report(string statId, int amount = 1)
    {
        SetStat(statId, GetStat(statId) + amount);
    }

    /// <summary>Sets the value of a stat, e.g. "buildings.farm" = 12. Use it for values that go up and down.</summary>
    public void SetStat(string statId, int value)
    {
        stats[statId] = value;

        for (int i = activeQuests.Count - 1; i >= 0; i--)
        {
            // An event handler can start or complete quests, so the list can change while it is traversed
            if (i < activeQuests.Count && activeQuests[i].UsesStat(statId))
                CheckQuest(activeQuests[i]);
        }
    }

    public int GetStat(string statId)
    {
        return stats.TryGetValue(statId, out int value) ? value : 0;
    }

    public bool IsCompleted(QuestDefinition quest)
    {
        return completedQuests.Contains(quest);
    }

    private void CheckQuest(QuestDefinition quest)
    {
        if (!AreObjectivesMet(quest))
        {
            QuestProgressed?.Invoke(quest);
            return;
        }

        activeQuests.Remove(quest);
        completedQuests.Add(quest);

        QuestCompleted?.Invoke(quest);
    }

    private bool AreObjectivesMet(QuestDefinition quest)
    {
        foreach (QuestObjective objective in quest.objectives)
        {
            if (GetStat(objective.StatId) < objective.RequiredAmount)
                return false;
        }

        return true;
    }
}
