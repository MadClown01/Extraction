# Architecture

## Scene composition

- [`GameSceneBootstrapper.Awake()`](Assets/Scripts/GameSceneBootstrapper.cs) creates the run models and presenters and passes in Inspector-assigned components. One `GamestateModel` holds money and upgrades across scene reloads for the play session.

## Gameplay and Unity

- **Models** own gameplay state and rules. [`GridPopulator`](Assets/Scripts/Models/GridPopulator.cs) generates the starting tiles, `TileModel` tracks drill progress, and [`PlayerModel`](Assets/Scripts/Models/PlayerModel.cs) applies drill speed and counts ore.
- **Views** handle rendering, input, physics, and camera behavior. [`PlayerMovement`](Assets/Scripts/Views/PlayerMovement.cs) applies thrust and caps Rigidbody2D speed.
- **Presenters** coordinate models and views. On each physics step, [`PlayerPresenter`](Assets/Scripts/Presenters/PlayerPresenter.cs) uses current contacts to update the sprite and drill the target. The bootstrapper updates chunks and refreshes the terrain collider after drilling.

## Grid and world coordinates

- Each rented tile view stores its current [`GridPosition`](Assets/Scripts/Domain/GridPosition.cs). Grid Y increases downward and Unity world Y increases upward. [`GridPresenter`](Assets/Scripts/Presenters/GridPresenter.cs) converts between the two, uses the cell to look up the tile model, and clears both entries when a tile breaks.
- `GridModel` retains mined cells and partial drill progress when chunks unload. The camera and boundary colliders use the bounds calculated by the grid presenter.
- [`GridView`](Assets/Scripts/Views/GridView.cs) combines the loaded tile colliders into one terrain outline and rebuilds it after mining or chunk changes. Drill contacts resolve back to individual occupied cells through `GridPresenter`.
