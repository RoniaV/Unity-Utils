# Quest System

A simple, game-independent quest system. The game reports **stats** (numbers) and the system tells you through an event when a quest has all its objectives met.

| Script | What it does |
|---|---|
| `QuestDefinition` | Asset that defines a quest: title, description and objectives. |
| `QuestObjective` | A condition: a stat (by id) has to reach an amount. |
| `QuestManager` | Singleton that keeps the stats and raises `QuestProgressed` and `QuestCompleted`. |

## How it works

1. Create a `QuestDefinition` asset (`Create > Scriptable Objects > Quest`) and add its objectives: a stat id (a string such as `buildings.farm`) and the required amount. A quest with several objectives is completed when **all** of them are met.
2. Add a `QuestManager` to the scene and assign the quests to track from the start.
3. Report the progress from your game code:

```csharp
// For counters that only grow: adds to the stat
QuestManager.I.Report("enemies.killed");
QuestManager.I.Report("coins.collected", 10);

// For values that go up and down: sets the stat
QuestManager.I.SetStat("buildings.farm", farmCount);
```

4. Listen to the completion and give the reward in your game:

```csharp
QuestManager.I.QuestCompleted += quest => ShowReward(quest);
```

## Rewards

The system does not know what a reward is, since that depends on the game. There are two options:

- React to `QuestCompleted` and decide the reward in your code.
- Create your own asset that inherits from `QuestDefinition` and add the reward to it:

```csharp
[CreateAssetMenu(menuName = "Scriptable Objects/Clicker Quest")]
public class ClickerQuest : QuestDefinition
{
    public Upgrade reward;
}
```

## Notes

- Stat ids are strings, so a typo is not detected. A static class with constants avoids it: `public const string FarmsBuilt = "buildings.farm";`.
- A quest started after its objectives were already met (the stats are kept) completes right away.
- The stats are not saved. To save the progress, store the values you report in your own save system and report them again when the game loads.
- Requires `Singleton<T>` (Programming Patterns).
