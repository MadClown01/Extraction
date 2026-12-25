using UnityEngine;
using UnityEngine.SceneManagement;
using Domain;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	private const int StartingMoney = 200;
	private static (int Balance, TechUpgrade OwnedTech) sessionProgress;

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

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSessionProgress()
	{
		sessionProgress = (StartingMoney, TechUpgrade.None);
	}

	private void Awake()
	{
		gamestateModel = new GamestateModel(sessionProgress.Balance, sessionProgress.OwnedTech);
		runHud = new RunHud(gameObject.scene);
		if (gamestateModel.HasWon)
		{
			StopRun();
			runHud.ShowVictory(gamestateModel.Balance);
			return;
		}

		var gridModel = new GridModel();
		var gridPopulator = new GridPopulator(gridModel, gridWidth, gridHeight);
		var gridPresenter = new GridPresenter(gridModel, gridView);

		playerModel = new PlayerModel(gamestateModel.DrillSpeed);
		playerMovement.SpeedMultiplier = gamestateModel.MovementSpeed;
		var playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, playerMovement, gridPresenter);

		int healthBonus = gamestateModel.ShipHealthBonus;
		int maxHealth = Mathf.Clamp(shipMaxHealth, 1, int.MaxValue - healthBonus) + healthBonus;
		shipHealthModel = new ShipHealthModel(maxHealth);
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
		StopRun();

		int payout = extracted ? gamestateModel.CreditExtraction(playerModel.OreHaul) : 0;
		if (payout > 0)
			UpdateSessionProgress();

		runHud.ShowRunResult(extracted, payout, RestartRun, BuyTech);
		runHud.UpdateTechTree(gamestateModel);
	}

	private void StopRun()
	{
		enabled = false;
		playerMovement.gameObject.SetActive(false);
	}

	private void BuyTech(TechUpgrade upgrade)
	{
		if (!gamestateModel.TryBuyTech(upgrade))
			return;

		UpdateSessionProgress();
		if (gamestateModel.HasWon)
			runHud.ShowVictory(gamestateModel.Balance);
		else
			runHud.UpdateTechTree(gamestateModel);
	}

	private void UpdateSessionProgress()
	{
		sessionProgress = (gamestateModel.Balance, gamestateModel.OwnedTech);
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
