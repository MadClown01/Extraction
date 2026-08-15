using System;

namespace Models
{
	public class GridPositionService
	{
		private readonly GridModel gridModel;
		private readonly PlayerModel player;

		public GridPositionService(GridModel gridModel, PlayerModel player)
		{
			this.gridModel = gridModel;
			this.player = player;
		}

		//public Tile? GetTileUnderPlayer(Guid playerId)
		//{
		//	var cell = GetPlayerCell(playerId);

		//	if (cell == null)
		//		return null;

		//	return gridModel.GetTile(cell.Value.Row, cell.Value.Col);
		//}
	}
}
