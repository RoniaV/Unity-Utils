# Programming Patterns

Small, self-contained building blocks used across projects. None of them depends on a specific game.

| Pattern | Files | Needs |
|---|---|---|
| Singleton | `Singleton/Singleton.cs` | - |
| Timer | `Timer/GameTimer.cs` | - |
| Object Pool | `Object Pool/ObjectPool.cs`, `Object Pool/GameObjectPool.cs` | - |
| State Machine | `State Machine/StateMachine.cs`, `State Machine/State.cs` | - |
| DontDestroy | `DontDestroy.cs` | - |

## Singleton

`Singleton<T>` is a base class for MonoBehaviour singletons. It destroys duplicates and, by default, keeps the object alive between scenes (`Persist Between Scenes` in the inspector).

```csharp
public class AudioManager : Singleton<AudioManager>
{
    public void PlayClick() { }
}

AudioManager.I.PlayClick();
```

If the derived class needs its own `Awake` or `OnDestroy`, override them and call the base version:

```csharp
protected override void Awake()
{
    base.Awake();
    // Your own initialization
}
```

## GameTimer

A countdown timer based on game time (`Time.time`). It does **not** need an Update or a Tick: you start it and check it whenever you need to. Because it uses game time, it pauses on its own when `Time.timeScale` is 0 (set `UseUnscaledTime` to avoid that).

### Quick guide

```csharp
private GameTimer timer = new GameTimer(2f);   // 2 seconds
```

**Do something after a delay**

```csharp
timer.Start();

void Update()
{
    if (timer.IsFinished)
    {
        Explode();
        timer.Stop();   // Without this, IsFinished stays true and Explode would be called every frame
    }
}
```

**Cooldown** (an action that can only be repeated every X seconds)

```csharp
if (!cooldown.IsRunning && shootPressed)
{
    Shoot();
    cooldown.Start();
}
```

**Repeat every X seconds**

```csharp
if (timer.IsFinished)
{
    SpawnEnemy();
    timer.Start();   // Restarts from the full duration
}
```

**Progress bar**

```csharp
fillImage.fillAmount = timer.Progress;   // 0 when it starts, 1 when it finishes
```

**Pause and resume**

```csharp
timer.Pause();
timer.Resume();   // Continues with the remaining time
```

### API

| Member | Description |
|---|---|
| `new GameTimer(duration, useUnscaledTime = false)` | Creates a stopped timer. |
| `Start()` / `Start(newDuration)` | Starts or restarts the countdown from the full duration. |
| `Pause()` / `Resume()` | Pauses the countdown and continues it with the remaining time. |
| `Stop()` | Cancels the countdown. `IsFinished` becomes false. |
| `IsFinished` | True once the duration has elapsed. It stays true until `Start()` or `Stop()`. |
| `IsRunning` | True while counting down. False when stopped, paused or finished. |
| `IsPaused` | True while paused. |
| `Remaining`, `Elapsed`, `Progress` | Seconds left, seconds elapsed and normalized progress (0 to 1). |
| `Duration`, `UseUnscaledTime` | Can be changed at any time. |

### Limitations

- It has no events: nothing calls you when it finishes, you check `IsFinished`. If you need callbacks, use a coroutine or a MonoBehaviour that polls the timer.
- It is not saved with the game and it is not meant for real-world time (use `DateTime` for that).

## Object Pool

- `ObjectPool<T>`: generic pool in plain C# (no Unity dependency), so it can pool any class. You provide how to create an item and, optionally, what to do when it is taken or released.
- `GameObjectPool`: MonoBehaviour that pools instances of a prefab, built on top of `ObjectPool<T>`. When the pool is empty it can **Grow** (create more instances) or **Recycle** (reuse the oldest instance, even if it is still in use).

```csharp
// Plain C# pool
var bulletPool = new ObjectPool<Bullet>(() => new Bullet(), bullet => bullet.Reset(), null, prewarm: 20);
Bullet bullet = bulletPool.Get();
bulletPool.Release(bullet);

// Prefab pool (assign the prefab in the inspector)
GameObject instance = gameObjectPool.Get(position, rotation);
gameObjectPool.Release(instance);
```

Unity includes its own `UnityEngine.Pool.ObjectPool<T>` since 2021.1. This one is kept because it is smaller and easier to read. If a script imports `UnityEngine.Pool`, the two names collide: use the full name of the one you want.

## State Machine

A minimal state machine. `StateMachine<TOwner>` runs the current state and `State<TOwner>` is the base class for states: override only the hooks you need (`Enter`, `Update`, `FixedUpdate`, `Exit`).

```csharp
public class Enemy : MonoBehaviour
{
    private StateMachine<Enemy> machine = new StateMachine<Enemy>();

    void Start()
    {
        machine.ChangeState(new IdleState(this, machine));
    }

    void Update()
    {
        machine.Update();
    }
}

public class IdleState : State<Enemy>
{
    public IdleState(Enemy owner, StateMachine<Enemy> machine) : base(owner, machine) { }

    public override void Update()
    {
        // machine.ChangeState(new ChaseState(owner, machine));
    }
}
```

`StateChanged` is raised on every change with the previous and the new state. For a more complete solution, see the Unity FSM System repository.

## DontDestroy

Keeps an object alive between scenes and destroys duplicates that share the same id (by default, the object name). It is useful for objects that exist in several scenes, so the original is not duplicated when you go back to the first scene. For managers, `Singleton<T>` does the same and also gives access to the instance.
