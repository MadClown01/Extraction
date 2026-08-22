using Models;
using Views;

namespace Presenters
{
	public class PlayerPresenter
	{
		public PlayerPresenter(
			PlayerModel playerModel,
			PlayerView playerView,
			PlayerCollision playerCollision,
			PlayerMovement playerMovement)
		{
			playerModel.UpdateFlying += playerView.SetFlying;

			playerModel.SetFlying(false);
		}
	}
}

