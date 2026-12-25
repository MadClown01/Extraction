using Domain;
using Models;
using UnityEngine;
using Views;

namespace Presenters
{
	public class GridPresenter : AbstractPresenter<GridModel, GridView>
	{
		public const float SurfaceY = 0.5f;
		private const int ChunkSize = 8;
		private const float LoadBuffer = 4f;

		private readonly TileView[,] activeTiles;
		private readonly int width;
		private readonly int height;
		private RectInt activeChunks;

		public Rect WorldBounds { get; }
		public Collider2D TerrainCollider => View.TerrainCollider;

		public GridPresenter(GridModel model, GridView view, float centerX, float skyHeight) : base(model, view)
		{
			width = model.Blocks.GetLength(0);
			height = model.Blocks.GetLength(1);
			activeTiles = new TileView[width, height];
			WorldBounds = new Rect(centerX - width * 0.5f, SurfaceY - height, width, height + skyHeight);
		}

		public void UpdateLoadedChunks(Rect viewport, Vector2 playerPosition)
		{
			float minColumn = Mathf.Max(0f, Mathf.Min(viewport.xMin, playerPosition.x) - LoadBuffer - WorldBounds.xMin);
			float maxColumn = Mathf.Min(width, Mathf.Max(viewport.xMax, playerPosition.x) + LoadBuffer - WorldBounds.xMin);
			float minRow = Mathf.Max(0f, SurfaceY - Mathf.Max(viewport.yMax, playerPosition.y) - LoadBuffer);
			float maxRow = Mathf.Min(height, SurfaceY - Mathf.Min(viewport.yMin, playerPosition.y) + LoadBuffer);

			RectInt nextChunks = default;
			if (minColumn < maxColumn && minRow < maxRow)
			{
				nextChunks = new RectInt();
				nextChunks.SetMinMax(
					new Vector2Int(Mathf.FloorToInt(minColumn / ChunkSize), Mathf.FloorToInt(minRow / ChunkSize)),
					new Vector2Int(Mathf.CeilToInt(maxColumn / ChunkSize), Mathf.CeilToInt(maxRow / ChunkSize)));
			}

			if (nextChunks == activeChunks)
				return;

			foreach (var chunk in activeChunks.allPositionsWithin)
			{
				if (!nextChunks.Contains(chunk))
					UnloadChunk(chunk);
			}

			foreach (var chunk in nextChunks.allPositionsWithin)
			{
				if (!activeChunks.Contains(chunk))
					LoadChunk(chunk);
			}

			activeChunks = nextChunks;
		}

		public TileModel GetTileModel(TileView tileView)
		{
			var cell = tileView.Cell;
			return Model.Blocks[cell.X, cell.Y];
		}

		public TileView GetActiveTileAt(Vector2 position)
		{
			int column = Mathf.FloorToInt(position.x - WorldBounds.xMin);
			int row = Mathf.FloorToInt(SurfaceY - position.y);
			if (column < 0 || column >= width || row < 0 || row >= height)
				return null;

			return activeTiles[column, row];
		}

		public void RemoveTile(TileView tileView)
		{
			var cell = tileView.Cell;
			ReleaseTile(tileView);
			Model.Blocks[cell.X, cell.Y] = null;
		}

		private void LoadChunk(Vector2Int chunk)
		{
			foreach (var cell in GetChunkCells(chunk).allPositionsWithin)
			{
				var tileModel = Model.Blocks[cell.x, cell.y];
				if (tileModel == null)
					continue;

				var position = new Vector2(WorldBounds.xMin + cell.x + 0.5f, -cell.y);
				activeTiles[cell.x, cell.y] = View.SpawnTile(tileModel.Type, new GridPosition(cell.x, cell.y),
					position, tileModel.DrillProgress);
			}
		}

		private void UnloadChunk(Vector2Int chunk)
		{
			foreach (var cell in GetChunkCells(chunk).allPositionsWithin)
			{
				var tileView = activeTiles[cell.x, cell.y];
				if (tileView != null)
					ReleaseTile(tileView);
			}
		}

		private RectInt GetChunkCells(Vector2Int chunk)
		{
			int x = chunk.x * ChunkSize;
			int y = chunk.y * ChunkSize;
			return new RectInt(x, y, Mathf.Min(ChunkSize, width - x), Mathf.Min(ChunkSize, height - y));
		}

		private void ReleaseTile(TileView tileView)
		{
			var cell = tileView.Cell;
			activeTiles[cell.X, cell.Y] = null;
			View.ReleaseTile(Model.Blocks[cell.X, cell.Y].Type, tileView);
		}
	}
}

