# Architecture

## Scene composition

- [`GameSceneBootstrapper.Awake()`](Assets/Scripts/GameSceneBootstrapper.cs) is the scene entry point. It creates plain C# models and presenters and passes Inspector-assigned Unity components to presenters through their constructors.

## Gameplay and Unity

- **Models** own gameplay state and rules. For example, [`GridPopulator`](Assets/Scripts/Models/GridPopulator.cs) chooses tile types, and [`PlayerModel`](Assets/Scripts/Models/PlayerModel.cs) owns the flying state and publishes changes through a C# event.
- **Views** are Unity components that handle rendering, input, physics, and camera behavior. The player splits sprite updates, movement, and collision callbacks into separate components. [`PlayerMovement`](Assets/Scripts/Views/PlayerMovement.cs) currently owns thrust and the speed cap alongside the Rigidbody2D calls.
- **Presenters** coordinate models and views. On each physics step, [`PlayerPresenter`](Assets/Scripts/Presenters/PlayerPresenter.cs) reads grounding and the drill target from current contacts, updates the player's flying state, and resolves the target through the grid presenter. `TileModel` retains drilling progress, and the grid presenter clears the cell and removes the view when the tile breaks.

## Grid and world coordinates

- Tiles store a [`GridPosition`](Assets/Scripts/Domain/GridPosition.cs) with Y increasing downward. Unity world Y increases upward. [`GridPresenter`](Assets/Scripts/Presenters/GridPresenter.cs) converts between the two and binds occupied cells in loaded chunks to views rented from `GridView`.
- `GridModel` retains mined cells and partial drill progress when chunks unload. The camera and boundary colliders use the bounds calculated by the grid presenter.
- [`GridView`](Assets/Scripts/Views/GridView.cs) combines the loaded tile colliders into one terrain outline and rebuilds it after mining or chunk changes. Drill contacts resolve back to individual occupied cells through `GridPresenter`.
