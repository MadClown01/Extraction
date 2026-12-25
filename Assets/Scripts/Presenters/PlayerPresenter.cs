using System;
using Models;
using UnityEngine;
using Views;

namespace Presenters
{
	public class PlayerPresenter
	{
		private readonly PlayerModel playerModel;
		private readonly GridPresenter gridPresenter;
		private readonly PlayerCollision playerCollision;
		private readonly Func<Vector2, TileView> getActiveTileAt;

		public PlayerPresenter(
			PlayerModel playerModel,
			PlayerView playerView,
			PlayerCollision playerCollision,
			PlayerMovement playerMovement,
			GridPresenter gridPresenter)
		{
			this.playerModel = playerModel;
			this.gridPresenter = gridPresenter;
			this.playerCollision = playerCollision;
			getActiveTileAt = gridPresenter.GetActiveTileAt;

			playerModel.UpdateFlying += playerView.SetFlying;
			playerMovement.PhysicsStep += HandlePhysicsStep;
			playerModel.SetFlying(true);
		}

		private void HandlePhysicsStep(Vector2 input, float deltaTime)
		{
			var tileView = playerCollision.FindDrillTarget(input, gridPresenter.TerrainCollider, getActiveTileAt,
				out var isGrounded);
			bool isFlying = !isGrounded || input.y > 0f;
			playerModel.SetFlying(isFlying);
			if (isFlying || tileView == null || !gridPresenter.TryGetTileModel(tileView, out var tileModel))
				return;

			if (playerModel.Drill(tileModel, deltaTime))
				gridPresenter.RemoveTile(tileView);
			else
				tileView.SetDrillProgress(tileModel.DrillProgress);
		}
	}
}

