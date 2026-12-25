# Architecture

## Scene composition

- [`GameSceneBootstrapper.Awake()`](Assets/Scripts/GameSceneBootstrapper.cs) is the scene entry point. It creates plain C# models and presenters and passes Inspector-assigned Unity components to presenters through their constructors.

## Gameplay and Unity

- **Models** own gameplay state and rules. For example, [`GridPopulator`](Assets/Scripts/Models/GridPopulator.cs) chooses tile types, and [`PlayerModel`](Assets/Scripts/Models/PlayerModel.cs) owns the flying state and publishes changes through a C# event.
- **Views** are Unity components that handle rendering, input, physics, and camera behavior. The player splits sprite updates, movement, and collision callbacks into separate components. [`PlayerMovement`](Assets/Scripts/Views/PlayerMovement.cs) currently owns thrust and the speed cap alongside the Rigidbody2D calls.
- **Presenters** coordinate models and views. [`PlayerPresenter`](Assets/Scripts/Presenters/PlayerPresenter.cs) connects the model’s flying event to the view’s sprite update. For collisions, it resolves the reported tile view through the grid presenter and forwards contact changes to the player model.

## Grid and world coordinates

- Tiles store a [`GridPosition`](Assets/Scripts/Domain/GridPosition.cs) with Y increasing downward. Unity world Y increases upward. [`GridPresenter`](Assets/Scripts/Presenters/GridPresenter.cs) converts between the two, asks `GridView` to spawn each tile, and records the model for each spawned view.
