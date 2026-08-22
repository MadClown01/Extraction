using Domain;
using Models;
using UnityEngine;
using Views;

namespace Presenters
{
	public class GridPresenter : AbstractPresenter<GridModel, GridView>
	{
		public GridPresenter(GridModel model, GridView view) : base(model, view)
		{
			// build tile views based on model
			foreach (var tileModel in model.Blocks)
			{
				var prefab = (tileModel.Type) switch
				{
					TileTypeEnum.Rock => view.TilePrefabRock,
					TileTypeEnum.Ore => view.TilePrefabOre,
					_ => view.TilePrefabAir
				};

				TileView.Instantiate(
					prefab,
					GridToWorld(tileModel.GridPosition),
					Quaternion.identity
				);
			}
		}

		public Vector2 GridToWorld(GridPosition gridPosition)
		{
			return new Vector2(gridPosition.X, 0 - gridPosition.Y);
		}

		public GridPosition WorldToGrid(int x, int y)
		{
			return new GridPosition(x, 0 - y);
		}
	}
}

