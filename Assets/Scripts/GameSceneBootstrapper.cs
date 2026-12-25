using UnityEngine;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	[SerializeField] private int gridWidth = 20;
	[SerializeField] private int gridHeight = 30;

	// Views
	[SerializeField] private GridView gridView;
	[SerializeField] private PlayerView playerView;
	[SerializeField] private PlayerCollision playerCollision;
	[SerializeField] private PlayerMovement playerMovement;

	// Models
	private GamestateModel gamestateModel;

	private void Awake()
	{
		var gridModel = new GridModel();
		var gridPopulator = new GridPopulator(gridModel, gridWidth, gridHeight);
		var gridPresenter = new GridPresenter(gridModel, gridView);

		var playerModel = new PlayerModel();
		var playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, playerMovement, gridPresenter);

		gamestateModel = new GamestateModel();
	}

	private void Update()
	{
		if (gamestateModel is null)
		{
			Debug.Log("it's null");
		}
		else
		{
			Debug.Log(gamestateModel.money);
			gamestateModel.Update();
		}
	}
}
