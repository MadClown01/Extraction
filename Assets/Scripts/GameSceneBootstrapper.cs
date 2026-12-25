using UnityEngine;
using UnityEngine.SceneManagement;
using Models;
using Presenters;
using Views;

public class GameSceneBootstrapper : MonoBehaviour
{
	private const string BalancePrefsKey = "Extraction.Balance";
	private const string ProgressPrefsKey = "Extraction.Progress";

	[System.Serializable]
	private struct SavedProgress
	{
		public int Balance;
		public bool HasDrillUpgrade;
		public bool HasShipHealthUpgrade;
	}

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

		var savedProgress = PlayerPrefs.HasKey(ProgressPrefsKey)
			? JsonUtility.FromJson<SavedProgress>(PlayerPrefs.GetString(ProgressPrefsKey))
			: new SavedProgress { Balance = PlayerPrefs.GetInt(BalancePrefsKey) };
		gamestateModel = new GamestateModel(savedProgress.Balance, savedProgress.HasDrillUpgrade,
			savedProgress.HasShipHealthUpgrade);

		playerModel = new PlayerModel(gamestateModel.DrillSpeed);
		var playerPresenter = new PlayerPresenter(playerModel, playerView, playerCollision, playerMovement, gridPresenter);

		int healthBonus = gamestateModel.ShipHealthBonus;
		int maxHealth = Mathf.Clamp(shipMaxHealth, 1, int.MaxValue - healthBonus) + healthBonus;
		shipHealthModel = new ShipHealthModel(maxHealth);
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
			SaveProgress();

		runHud.ShowRunResult(extracted, payout, RestartRun, BuyDrillUpgrade, BuyShipHealthUpgrade);
		runHud.UpdateUpgradeShop(gamestateModel);
	}

	private void BuyDrillUpgrade()
	{
		if (!gamestateModel.TryBuyDrillUpgrade())
			return;

		SaveProgress();
		runHud.UpdateUpgradeShop(gamestateModel);
	}

	private void BuyShipHealthUpgrade()
	{
		if (!gamestateModel.TryBuyShipHealthUpgrade())
			return;

		SaveProgress();
		runHud.UpdateUpgradeShop(gamestateModel);
	}

	private void SaveProgress()
	{
		var progress = new SavedProgress
		{
			Balance = gamestateModel.Balance,
			HasDrillUpgrade = gamestateModel.HasDrillUpgrade,
			HasShipHealthUpgrade = gamestateModel.HasShipHealthUpgrade
		};
		PlayerPrefs.SetString(ProgressPrefsKey, JsonUtility.ToJson(progress));
		PlayerPrefs.Save();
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
