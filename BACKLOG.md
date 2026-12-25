# Backlog

## Next milestone — Mining proof of concept

Follow the mining rules in [GAME_DESIGN.md](GAME_DESIGN.md).

- [x] Select a tile from current physics contacts and movement input, track progress per tile, and clear the grid cell, view, and collider when it breaks.
- [x] Use the existing rock and ore sprites and darken each tile as drilling progresses.
- [x] Compile gameplay scripts with Unity’s project compiler arguments. The batch Editor exited during startup.
- [ ] User Play Mode check. Drill down and sideways while grounded. Release input, break contact, or fly to check that progress pauses and resumes. Spot ore through rock, check that it takes longer to drill than rock, and fly back up through the tunnel.

## Ship HP

- [x] Implement ship HP, timed damage, and the ship HP HUD.
- [x] End the run on ship destruction and show the game-over screen.
- [x] Add Restart to the game-over screen.
- [ ] User Play Mode check. Move the camera to check that the HUD stays pinned, verify the initial drain and later increase, and check that game over stops movement and drilling.
- [ ] User Play Mode check. Restart twice and verify that the player respawns, the dig site resets, and the ship starts at full HP each time.
- [x] End the run on successful extraction.
- [ ] User Play Mode check. Leave the ship and fly back with HP remaining. Confirm the success screen appears once and Restart starts a fresh run.

Ore hauling, extraction payouts, and upgrades are later milestones.
