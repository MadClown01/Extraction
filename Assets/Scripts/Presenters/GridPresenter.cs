using System.Collections.Generic;
using Domain;
using Models;
using UnityEngine;
using Views;

namespace Presenters
{
	public class GridPresenter : AbstractPresenter<GridModel, GridView>
	{
		private readonly Dictionary<TileView, TileModel> tileModelsByView = new Dictionary<TileView, TileModel>();

		public GridPresenter(GridModel model, GridView view) : base(model, view)
		{
			// build tile views based on model
			foreach (var tileModel in model.Blocks)
			{
				if (tileModel == null)
					continue;

				var prefab = (tileModel.Type) switch
				{
					TileTypeEnum.Rock => view.TilePrefabRock,
					TileTypeEnum.Ore => view.TilePrefabOre,
					_ => view.TilePrefabAir
				};

				var tileView = view.SpawnTile(prefab, GridToWorld(tileModel.GridPosition));
				tileModelsByView.Add(tileView, tileModel);
			}
		}

		public bool TryGetTileModel(TileView tileView, out TileModel tileModel)
		{
			return tileModelsByView.TryGetValue(tileView, out tileModel);
		}

		public void RemoveTile(TileView tileView)
		{
			if (!tileModelsByView.Remove(tileView, out var tileModel))
				return;

			Model.ClearTile(tileModel);
			View.RemoveTile(tileView);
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

