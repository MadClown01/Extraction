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
					new Vector2(tileModel.X, 0 - tileModel.Y),
					Quaternion.identity
				);
			}
		}
	}
}

