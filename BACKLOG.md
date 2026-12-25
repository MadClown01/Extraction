# Backlog

## Code maintenance

- [x] Simplify session progress, active tile lookup, and physics step coordination.

## Performance

- [x] Enable Rigidbody2D interpolation on the player to smooth camera scrolling.
- [ ] Compare idle, flight, and restart frame times in Unity. Check scrolling after enabling interpolation and use CPU/GPU timings to identify remaining frame costs.

## Larger dig site

- [x] Prototype a configurable 96 × 160 grid. Center the ship and spawn, derive collision and camera limits from the same world bounds, and extend background coverage.
- [x] Keep terrain and drilling progress in the grid model. Reuse tile views and colliders in buffered chunks around the viewport and player.
- [ ] Check boundary collisions and camera framing across viewport sizes. Verify mined and partially drilled cells survive leaving and reentering a chunk. Profile startup, restart, and chunk crossings.

## Next milestone — Mining proof of concept

Follow the mining rules in [GAME_DESIGN.md](GAME_DESIGN.md).

- [x] Select a tile from current physics contacts and movement input, track progress per tile, and clear the grid cell, view, and collider when it breaks.
- [x] Use the existing rock and ore sprites and darken each tile as drilling progresses.
- [x] Filter floor seam contacts from sideways drilling in both directions.
- [x] Merge loaded tile colliders into one continuous outline to remove interior floor edges.
- [x] Compile gameplay scripts with Unity’s project compiler arguments. The batch Editor exited during startup.
- [ ] User Play Mode check. Cross surface and tunnel seams in both directions, including at a chunk boundary. Check for smooth movement, then drill down and into a tile at ship height. Release input, break contact, or fly to check that progress pauses and resumes. Spot ore through rock, check that it takes longer to drill than rock, and fly back up through the tunnel.

## Ship HP

- [x] Implement ship HP, timed damage, and the ship HP HUD.
- [x] End the run on ship destruction and show the game-over screen.
- [x] Add Restart to the game-over screen.
- [ ] User Play Mode check. Move the camera to check that the HUD stays pinned, verify the initial drain and later increase, and check that game over stops movement and drilling.
- [ ] User Play Mode check. Restart twice and verify that the player respawns, the dig site resets, and the ship starts at full HP each time.
- [x] End the run on successful extraction.
- [ ] User Play Mode check. Leave the ship and fly back with HP remaining. Confirm the success screen appears once and Restart starts a fresh run.

## Ore hauling

- [x] Track ore collected during the run and show the total in the HUD.
- [ ] User Play Mode check. Break ore and rock, confirm the ore count only rises when ore breaks, and restart to check that the haul resets.

## Extraction payouts

- [x] Pay out the haul on successful extraction and show the balance.
- [ ] User Play Mode check. Extract with ore, restart, and confirm the balance carries over. Lose a later run while carrying ore and verify the balance stays the same.

## Upgrades

- [x] Sell permanent drill speed, movement speed, and max ship HP upgrades in a connected tech tree between runs.
- [ ] User Play Mode check. Buy a first-tier node and verify the balance, ownership, and next-run effect. Check that dependency links unlock later nodes.
- [x] Add the ultimate upgrade and show victory when it is purchased.
- [x] Keep progress in memory for the current play session.
- [x] Add New Game to Victory and bind the 100-money test cheat to the 1 key.
- [ ] User Play Mode check. Start at zero, press 1 twice, and buy through the tree. Choose New Game from Victory and confirm the balance, upgrades, and victory reset. Restarting a run before victory should carry over money and upgrades.
