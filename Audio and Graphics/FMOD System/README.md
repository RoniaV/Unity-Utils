# FMOD System

The scripts I use to work with FMOD in Unity. They are shared between projects, and only the list of events (`FMODEvents`) changes from one project to another.

| Script | What it does |
|---|---|
| `SoundManager` | Plays one shots (2D or at a position) and creates event instances that are released when they are not needed. |
| `FMODEvents` | Central list of the `EventReference` of the project. It is a template: replace the examples with your events. |
| `MusicManager` | Plays one music event at a time, optional extra layers (e.g. a heartbeat) and sets parameters. |
| `Examples/ExampleMusicController` | Example of how to wrap `MusicManager` with the rules of a specific game. Not needed by the system. |

All of them are singletons, so they need `Singleton<T>` (Programming Patterns).

## Usage

```csharp
// One shots
SoundManager.I.PlaySound(FMODEvents.I.buttonClick);
SoundManager.I.PlaySound(FMODEvents.I.exampleSfx, transform.position);

// Music
MusicManager.I.PlayMusic(FMODEvents.I.music);
MusicManager.I.SetParameter("intensity", 0.5f);
MusicManager.I.PlayLayer(FMODEvents.I.exampleSfx);   // Extra event over the music
MusicManager.I.StopMusic();
```

- `PlayMusic` does nothing if that music is already playing, so it can be called every time a scene loads. If another music is playing, it fades out.
- `SetParameter` applies to the music and to all the layers. An event that does not have that parameter ignores it.
- `Examples/ExampleMusicController` shows how the music rules of a game (scene types, a heartbeat that only plays during gameplay, intensity by progress) are written on top of `MusicManager`, so the manager itself stays generic.

## Installing FMOD in Unity

1. Install [FMOD Studio](https://fmod.com/download) to create the audio content (banks).
2. In Unity, open the Asset Store (`Window > Asset Store`) or the Package Manager (`My Assets`), search for **FMOD for Unity**, download it and import everything. A specific version can be downloaded from the [FMOD download page](https://fmod.com/download) and imported as a package.
3. Open `FMOD > Edit Settings` and choose the source of your content: link your FMOD Studio project or a folder with the built banks.
4. Build the banks in FMOD Studio and use `EventReference` fields in your scripts. Assign them in the inspector.

The integration is free to install, but a title released with FMOD needs the appropriate FMOD license (free for indies under the conditions of the licensing guide).

## Useful links

- [FMOD for Unity documentation](https://fmod.com/docs/unity)
- [User guide (installation and first steps)](https://fmod.com/docs/2.03/unity/user-guide.html)
- [Integration tutorial](https://fmod.com/unity-integrate)
- [FMOD for Unity in the Asset Store](https://assetstore.unity.com/packages/tools/fmod-for-unity-2049937)
- [Integration source code](https://github.com/fmod/UnityIntegration)
- [FMOD downloads](https://fmod.com/download)
