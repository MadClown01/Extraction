# Extraction

The player leaves their ship to mine and returns to it to extract.

- The dig site is a wide, deep grid below a continuous surface. Invisible, undrillable boundaries keep the player inside the site above and below ground.
- While grounded, the player mines rock and ore by pressing down into the floor or sideways into tiles beside the middle of the ship. Harder tiles take longer to drill, and partial drilling progress persists when the player breaks contact.
- Ore is visible through intervening rock within the camera view. The tile type reveals the mineral and its hardness. Breaking an ore tile adds one unit to the haul. Each run starts with an empty haul, and the proof of concept has no carry limit.
- The player flies back up through the tunnels to reach the ship. Flight uses no fuel, and ship HP limits time underground.
- More valuable minerals lie deeper underground. Enemies target only the ship. For the proof of concept, the waves are represented by ship HP dropping faster as the run goes on.
- During the run, the HUD always shows remaining ship HP, its current rate of change, the amount of ore carried, and the money balance.
- The prototype has 100 base ship HP, loses 1 HP per second from the start, and loses 2 HP per second starting at 50 seconds.
- After leaving the ship, returning to it while it still has HP immediately ends the run in a successful extraction. If the ship is destroyed first, the player dies and the game-over screen explains why the run ended.
- A new game starts with zero money and no upgrades. Money and upgrades carry across runs within that play session. A successful extraction pays one unit of money per ore in the prototype. Ship destruction forfeits the current haul.
- After either run outcome, the player can spend money on three tiers each of ship HP, movement speed, and drill speed. The final ship HP and drill tiers also require the first movement tier. Bonuses stack within each branch and apply from the next run.
- The ultimate upgrade requires the final tier of all three branches and costs 50 money. Buying it wins the game immediately. The player can start a new game from Victory.
- The player can restart after a successful extraction or game over. Each run starts at a fresh dig site with the ship at full HP.
- In the proof of concept, repeated shallow runs can earn enough to win. Diving deeper earns money faster.

## Open questions

- How long should a safe shallow run and a risky deep run take with starting gear?
- How much more should a deep haul earn compared with a shallow haul?
