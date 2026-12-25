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

## Ore hauling

- [x] Track ore collected during the run and show the total in the HUD.
- [ ] User Play Mode check. Break ore and rock, confirm the ore count only rises when ore breaks, and restart to check that the haul resets.

## Extraction payouts

- [x] Pay out the haul on successful extraction and show the saved balance.
- [ ] User Play Mode check. Extract with ore, restart, and confirm the balance carries over. Lose a later run while carrying ore and verify the balance stays the same.

## Upgrades

- [x] Sell permanent drill speed and max ship HP upgrades between runs.
- [ ] User Play Mode check. Buy an upgrade, check the balance and ownership, then restart and verify the effect. Check that unaffordable and already owned upgrades cannot be purchased.
- [ ] Implement the ultimate upgrade and win condition.
