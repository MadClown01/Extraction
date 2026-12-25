using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Domain;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	private const int MoneyCheatAmount = 100;
	private static GamestateModel gamestateModel = new();

	[SerializeField, Min(2)] private int gridWidth = 96;
	[SerializeField, Min(1)] private int gridHeight = 160;
	[SerializeField, Min(5f)] private float skyHeight = 24f;
	[SerializeField, Min(1)] private int shipMaxHealth = 100;
	[SerializeField, Min(0.1f)] private float extractionRadius = 1.25f;

	// Views
	[SerializeField] private GridView gridView;
	[SerializeField] private CameraFollow cameraFollow;
	[SerializeField] private PlayerView playerView;
	[SerializeField] private PlayerCollision playerCollision;
	[SerializeField] private PlayerMovement playerMovement;
	[SerializeField] private Transform ship;

	private GridPresenter gridPresenter;
	private PlayerPresenter playerPresenter;
	private PlayerModel playerModel;
	private ShipHealthModel shipHealthModel;
	private RunHud runHud;
	private bool runEnded;
	private bool hasLeftShip;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSessionProgress()
	{
		gamestateModel = new GamestateModel();
	}

	private void Awake()
	{
		runHud = new RunHud(gameObject.scene);
		if (gamestateModel.HasWon)
		{
			StopRun();
			ShowVictory();
			return;
		}

		var gridModel = new GridModel(Mathf.Max(2, gridWidth), Mathf.Max(1, gridHeight));
		gridPresenter = new GridPresenter(gridModel, gridView, ship.position.x, Mathf.Max(5f, skyHeight));
		gridView.ConfigureWorld(gridPresenter.WorldBounds, GridPresenter.SurfaceY);
		cameraFollow.Configure(gridPresenter.WorldBounds);
		UpdateTerrain();

		playerModel = new PlayerModel(gamestateModel.DrillSpeed);
		playerMovement.SpeedMultiplier = gamestateModel.MovementSpeed;
		playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, gridPresenter);
		playerMovement.PhysicsStep += HandlePhysicsStep;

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
		if (Keyboard.current?.digit1Key.wasPressedThisFrame == true)
		{
			gamestateModel.CreditMoney(MoneyCheatAmount);
			if (runEnded)
				runHud.UpdateTechTree(gamestateModel);
			else
				runHud.SetBalance(gamestateModel.Balance);
		}

		if (runEnded)
			return;

		if (shipHealthModel.AdvanceTime(Time.deltaTime))
			UpdateShipHealthHud();

		if (shipHealthModel.IsDestroyed)
		{
			EndRun(extracted: false);
			return;
		}

		Vector2 offsetFromShip = playerMovement.transform.position - ship.position;
		bool isAtShip = offsetFromShip.sqrMagnitude <= extractionRadius * extractionRadius;
		if (!isAtShip)
			hasLeftShip = true;
		else if (hasLeftShip)
			EndRun(extracted: true);
	}

	private void HandlePhysicsStep(Vector2 input, float deltaTime)
	{
		// Use current contacts before changing the terrain collider.
		playerPresenter.HandlePhysicsStep(input, deltaTime);
		UpdateTerrain();
	}

	private void UpdateTerrain()
	{
		Vector2 playerPosition = playerMovement.Position;
		gridPresenter.UpdateLoadedChunks(cameraFollow.GetViewport(playerPosition), playerPosition);
		gridView.RefreshTerrainCollision();
	}

	private void UpdateShipHealthHud()
	{
		runHud.SetHealth(shipHealthModel.CurrentHealth, shipHealthModel.MaxHealth,
			shipHealthModel.HealthChangePerSecond);
	}

	private void EndRun(bool extracted)
	{
		StopRun();

		int payout = extracted ? gamestateModel.CreditMoney(playerModel.OreHaul) : 0;
		runHud.ShowRunResult(extracted, payout, RestartRun, BuyTech);
		runHud.UpdateTechTree(gamestateModel);
	}

	private void StopRun()
	{
		runEnded = true;
		playerMovement.gameObject.SetActive(false);
	}

	private void BuyTech(TechUpgrade upgrade)
	{
		if (!gamestateModel.TryBuyTech(upgrade))
			return;

		if (gamestateModel.HasWon)
			ShowVictory();
		else
			runHud.UpdateTechTree(gamestateModel);
	}

	private void ShowVictory()
	{
		enabled = false;
		runHud.ShowVictory(gamestateModel.Balance, StartNewGame);
	}

	private void RestartRun()
	{
		enabled = false;
		SceneManager.LoadScene(gameObject.scene.buildIndex);
	}

	private void StartNewGame()
	{
		ResetSessionProgress();
		RestartRun();
	}

	private void OnDestroy()
	{
		if (playerMovement != null)
			playerMovement.PhysicsStep -= HandlePhysicsStep;
		runHud?.Destroy();
	}
}
