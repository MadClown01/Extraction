using UnityEngine;
using UnityEngine.SceneManagement;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	[SerializeField] private int gridWidth = 20;
	[SerializeField] private int gridHeight = 30;
	[SerializeField, Min(1)] private int shipMaxHealth = 100;

	// Views
	[SerializeField] private GridView gridView;
	[SerializeField] private PlayerView playerView;
	[SerializeField] private PlayerCollision playerCollision;
	[SerializeField] private PlayerMovement playerMovement;

	// Models
	private GamestateModel gamestateModel;
	private ShipHealthModel shipHealthModel;
	private ShipHealthHud shipHealthHud;

	private void Awake()
	{
		var gridModel = new GridModel();
		var gridPopulator = new GridPopulator(gridModel, gridWidth, gridHeight);
		var gridPresenter = new GridPresenter(gridModel, gridView);

		var playerModel = new PlayerModel();
		var playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, playerMovement, gridPresenter);

		gamestateModel = new GamestateModel();
		shipHealthModel = new ShipHealthModel(Mathf.Max(1, shipMaxHealth));
		shipHealthHud = new ShipHealthHud(gameObject.scene);
		UpdateShipHealthHud();
	}

	private void Update()
	{
		if (shipHealthModel.AdvanceTime(Time.deltaTime))
		{
			UpdateShipHealthHud();
			if (shipHealthModel.IsDestroyed)
			{
				playerMovement.gameObject.SetActive(false);
				shipHealthHud.ShowGameOver(RestartRun);
				enabled = false;
				return;
			}
		}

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

	private void UpdateShipHealthHud()
	{
		shipHealthHud.SetHealth(shipHealthModel.CurrentHealth, shipHealthModel.MaxHealth,
			shipHealthModel.HealthChangePerSecond);
	}

	private void RestartRun()
	{
		SceneManager.LoadScene(gameObject.scene.buildIndex);
	}

	private void OnDestroy()
	{
		shipHealthHud?.Destroy();
	}
}
