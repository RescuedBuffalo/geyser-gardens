# Project Map

Read `Docs/Architecture/RuntimeArchitecture.md` for the durable architecture.
Use this file as the short routing guide.

| Change | Primary files |
| --- | --- |
| Economy, pressure, power, research, objectives | `Core/ParkSimulation.cs`, `Core/ParkTypes.cs` |
| Grid and connectivity | `Core/SteamNetworkModel.cs` |
| Persistence or migration | `Core/ParkSaveData.cs`, export/restore in `ParkSimulation.cs` |
| Fixed-step runtime, world commands, agents | `Runtime/ParkWorld.cs` |
| Startup | `Runtime/GeyserGardensBootstrap.cs` |
| Input or camera | `Runtime/ParkInputController.cs`, `Runtime/IsometricCameraController.cs` |
| HUD, tutorial, journal, tooltip | `Presentation/ParkHud.cs`, tutorial contracts in `ParkSimulation.cs` |
| Structures, visitors, wildlife visuals | `Presentation/WorldActors.cs` |
| Procedural art | `Presentation/RuntimeArtFactory.cs` |
| Notices, audio, particles | `Presentation/WorldFeedback.cs` |
| Deterministic tests | `Tests/EditMode/ParkSimulationTests.cs` |
| Runtime tests | `Tests/PlayMode/BisonBasinPlayModeTests.cs` |

Project-relative source prefix:
`Assets/GeyserGardens/Scripts/Runtime/`.

Startup scene: `Assets/Scenes/SampleScene.unity`.
