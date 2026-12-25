using Models;
using Views;

namespace Presenters
{
	public class PlayerPresenter
	{
		private readonly PlayerModel playerModel;
		private readonly GridPresenter gridPresenter;

		public PlayerPresenter(
			PlayerModel playerModel,
			PlayerView playerView,
			PlayerCollision playerCollision,
			GridPresenter gridPresenter)
		{
			this.playerModel = playerModel;
			this.gridPresenter = gridPresenter;

			playerModel.UpdateFlying += playerView.SetFlying;
			playerCollision.OnCollisionEnter += HandleTileEnter;
			playerCollision.OnCollisionExit += HandleTileExit;

			playerModel.SetFlying(false);
		}

		private void HandleTileEnter(TileView tileView)
		{
			if (gridPresenter.TryGetTileModel(tileView, out var tileModel))
			{
				playerModel.HandleOnCollisionEnter(tileModel);
			}
		}

		private void HandleTileExit(TileView tileView)
		{
			if (gridPresenter.TryGetTileModel(tileView, out var tileModel))
			{
				playerModel.HandleOnCollisionExit(tileModel);
			}
		}
	}
}

