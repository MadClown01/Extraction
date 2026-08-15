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
				var prefab =  (tileModel.Type) switch
				{
					TileTypeEnum.Rock => view.TilePrefabRock,
					TileTypeEnum.Ore => view.TilePrefabOre,
					_ => view.TilePrefabAir
				};

				var tileView = GameObject.Instantiate(
					prefab,
					new Vector2(tileModel.X, tileModel.Y),
					Quaternion.identity
				);
			}
		}
	}
}

