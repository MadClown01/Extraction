using UnityEngine;
using UnityEngine.SceneManagement;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	private const string BalancePrefsKey = "Extraction.Balance";

	[SerializeField] private int gridWidth = 20;
	[SerializeField] private int gridHeight = 30;
	[SerializeField, Min(1)] private int shipMaxHealth = 100;
	[SerializeField, Min(0.1f)] private float extractionRadius = 1.25f;

	// Views
	[SerializeField] private GridView gridView;
	[SerializeField] private PlayerView playerView;
	[SerializeField] private PlayerCollision playerCollision;
	[SerializeField] private PlayerMovement playerMovement;
	[SerializeField] private Transform ship;

	// Models
	private GamestateModel gamestateModel;
	private PlayerModel playerModel;
	private ShipHealthModel shipHealthModel;
	private RunHud runHud;

	private void Awake()
	{
		var gridModel = new GridModel();
		var gridPopulator = new GridPopulator(gridModel, gridWidth, gridHeight);
		var gridPresenter = new GridPresenter(gridModel, gridView);

		playerModel = new PlayerModel();
		var playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, playerMovement, gridPresenter);

		gamestateModel = new GamestateModel(PlayerPrefs.GetInt(BalancePrefsKey));
		shipHealthModel = new ShipHealthModel(Mathf.Max(1, shipMaxHealth));
		runHud = new RunHud(gameObject.scene);
		playerModel.OreHaulChanged += runHud.SetOreHaul;
		runHud.SetOreHaul(playerModel.OreHaul);
		runHud.SetBalance(gamestateModel.Balance);
		UpdateShipHealthHud();
	}

	private void Update()
	{
		if (shipHealthModel.AdvanceTime(Time.deltaTime))
			UpdateShipHealthHud();

		if (shipHealthModel.IsDestroyed)
		{
			EndRun(extracted: false);
			return;
		}

		Vector2 offsetFromShip = playerMovement.transform.position - ship.position;
		bool isAtShip = offsetFromShip.sqrMagnitude <= extractionRadius * extractionRadius;
		if (gamestateModel.UpdateShipProximity(isAtShip))
			EndRun(extracted: true);
	}

	private void UpdateShipHealthHud()
	{
		runHud.SetHealth(shipHealthModel.CurrentHealth, shipHealthModel.MaxHealth,
			shipHealthModel.HealthChangePerSecond);
	}

	private void EndRun(bool extracted)
	{
		enabled = false;
		playerMovement.gameObject.SetActive(false);

		int payout = extracted ? gamestateModel.CreditExtraction(playerModel.OreHaul) : 0;
		if (payout > 0)
		{
			PlayerPrefs.SetInt(BalancePrefsKey, gamestateModel.Balance);
			PlayerPrefs.Save();
			runHud.SetBalance(gamestateModel.Balance);
		}

		runHud.ShowRunResult(extracted, payout, gamestateModel.Balance, RestartRun);
	}

	private void RestartRun()
	{
		SceneManager.LoadScene(gameObject.scene.buildIndex);
	}

	private void OnDestroy()
	{
		runHud?.Destroy();
	}
}
