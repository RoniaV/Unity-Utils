using UnityEngine;

/// <summary>Asset that defines a quest: a title and the objectives that must all be met to complete it.</summary>
[CreateAssetMenu(fileName = "Quest", menuName = "Scriptable Objects/Quest")]
public class QuestDefinition : ScriptableObject
{
    [field: SerializeField] public string title { get; private set; }
    [field: SerializeField, TextArea(2, 5)] public string description { get; private set; }
    [field: SerializeField] public QuestObjective[] objectives { get; private set; }


    public bool UsesStat(string statId)
    {
        foreach (QuestObjective objective in objectives)
        {
            if (objective.StatId == statId)
                return true;
        }

        return false;
    }
}
