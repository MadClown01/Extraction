using Models;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Views
{
	public class RunHud
	{
		private readonly GameObject root;
		private readonly Text readout;
		private readonly Text rateReadout;
		private readonly Text oreReadout;
		private readonly Text balanceReadout;
		private readonly Image fill;
		private Text shopBalance;
		private Button drillUpgrade;
		private Button shipHealthUpgrade;

		public RunHud(Scene scene)
		{
			root = new GameObject("Run HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
			if (root.scene != scene)
				SceneManager.MoveGameObjectToScene(root, scene);
			root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
			var scaler = root.GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1280, 720);
			scaler.matchWidthOrHeight = 0.5f;

			var panel = CreateImage("Run Status Panel", root.transform, new Color32(17, 24, 31, 240));
			var topLeft = new Vector2(0, 1);
			var panelRect = panel.rectTransform;
			panelRect.anchorMin = topLeft;
			panelRect.anchorMax = topLeft;
			panelRect.pivot = topLeft;
			panelRect.anchoredPosition = new Vector2(16, -16);
			panelRect.sizeDelta = new Vector2(280, 112);

			var label = new GameObject("Ship HP Readout", typeof(RectTransform), typeof(Text));
			label.transform.SetParent(panel.transform, false);
			readout = label.GetComponent<Text>();
			readout.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			readout.fontSize = 18;
			readout.fontStyle = FontStyle.Bold;
			readout.alignment = TextAnchor.MiddleLeft;
			readout.color = new Color32(240, 246, 250, 255);
			readout.raycastTarget = false;
			SetBounds(readout.rectTransform, topLeft, Vector2.one,
				new Vector2(12, -31), new Vector2(-92, -9));

			var rateLabel = new GameObject("Ship HP Rate", typeof(RectTransform), typeof(Text));
			rateLabel.transform.SetParent(panel.transform, false);
			rateReadout = rateLabel.GetComponent<Text>();
			rateReadout.font = readout.font;
			rateReadout.fontSize = 16;
			rateReadout.alignment = TextAnchor.MiddleRight;
			rateReadout.color = new Color32(193, 207, 219, 255);
			rateReadout.raycastTarget = false;
			SetBounds(rateReadout.rectTransform, Vector2.one, Vector2.one,
				new Vector2(-88, -31), new Vector2(-12, -9));

			var track = CreateImage("Ship HP Track", panel.transform, new Color32(52, 65, 77, 255));
			SetBounds(track.rectTransform, topLeft, Vector2.one,
				new Vector2(12, -50), new Vector2(-12, -40));

			fill = CreateImage("Ship HP Fill", track.transform, new Color32(86, 220, 164, 255));
			SetBounds(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

			oreReadout = CreateText("Ore Haul", panel.transform, string.Empty, 18, readout.color, TextAnchor.MiddleLeft);
			oreReadout.fontStyle = FontStyle.Bold;
			SetBounds(oreReadout.rectTransform, Vector2.zero, Vector2.right,
				new Vector2(12, 32), new Vector2(-12, 54));

			balanceReadout = CreateText("Money Balance", panel.transform, string.Empty, 18, readout.color,
				TextAnchor.MiddleLeft);
			balanceReadout.fontStyle = FontStyle.Bold;
			SetBounds(balanceReadout.rectTransform, Vector2.zero, Vector2.right,
				new Vector2(12, 10), new Vector2(-12, 32));
		}

		public void SetHealth(int current, int maximum, int healthChangePerSecond)
		{
			float fraction = (float)current / maximum;
			readout.text = $"SHIP HP   {current} / {maximum}";
			rateReadout.text = $"{healthChangePerSecond:+0;-0;0} HP/s";
			fill.rectTransform.anchorMax = new Vector2(fraction, 1);
			fill.color = fraction <= 0.25f
				? new Color32(255, 104, 100, 255)
				: new Color32(86, 220, 164, 255);
		}

		public void SetOreHaul(int amount)
		{
			oreReadout.text = $"ORE   {amount}";
		}

		public void SetBalance(int balance)
		{
			balanceReadout.text = $"MONEY   {balance:N0}";
		}

		public void ShowRunResult(bool extracted, int payout, UnityAction restartRun, UnityAction buyDrillUpgrade,
			UnityAction buyShipHealthUpgrade)
		{
			root.AddComponent<GraphicRaycaster>();
			if (EventSystem.current == null)
			{
				root.AddComponent<EventSystem>();
				root.AddComponent<InputSystemUIInputModule>();
			}

			var screen = CreateImage("Run Result Screen", root.transform, new Color32(17, 24, 31, 255));
			SetBounds(screen.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

			string result = extracted
				? $"<size=42><b>Extraction Successful</b></size>\nPayout +{payout:N0}"
				: "<size=42><b>Game Over</b></size>\nShip destroyed";
			var message = CreateText("Run Result Message", screen.transform, result, 22, readout.color);
			var middleLeft = new Vector2(0, 0.5f);
			var middleRight = new Vector2(1, 0.5f);
			SetBounds(message.rectTransform, middleLeft, middleRight, new Vector2(16, 48), new Vector2(-16, 152));

			shopBalance = CreateText("Shop Balance", screen.transform, string.Empty, 20, readout.color);
			SetBounds(shopBalance.rectTransform, middleLeft, middleRight, new Vector2(16, 14), new Vector2(-16, 44));
			drillUpgrade = CreateResultButton("Drill Upgrade", screen.transform, 304, -16);
			drillUpgrade.onClick.AddListener(buyDrillUpgrade);
			shipHealthUpgrade = CreateResultButton("Ship HP Upgrade", screen.transform, 304, -66);
			shipHealthUpgrade.onClick.AddListener(buyShipHealthUpgrade);

			var restart = CreateResultButton("Restart", screen.transform, 176, -126);
			restart.image.color = new Color32(86, 220, 164, 255);
			var restartLabel = restart.GetComponentInChildren<Text>();
			restartLabel.text = "Restart";
			restartLabel.color = screen.color;
			restart.onClick.AddListener(() =>
			{
				restart.interactable = false;
				drillUpgrade.interactable = false;
				shipHealthUpgrade.interactable = false;
				restartRun();
			});
			restart.Select();
		}

		public void UpdateUpgradeShop(GamestateModel progress)
		{
			shopBalance.text = $"Balance {progress.Balance:N0}";
			SetUpgradeButton(drillUpgrade, $"Drill speed +{GamestateModel.DrillUpgradeMultiplier - 1f:P0}",
				GamestateModel.DrillUpgradeCost, progress.HasDrillUpgrade, progress.CanBuyDrillUpgrade);
			SetUpgradeButton(shipHealthUpgrade, $"Max ship HP +{GamestateModel.ShipHealthUpgradeBonus}",
				GamestateModel.ShipHealthUpgradeCost, progress.HasShipHealthUpgrade, progress.CanBuyShipHealthUpgrade);
		}

		public void Destroy()
		{
			Object.Destroy(root);
		}

		private Button CreateResultButton(string name, Transform parent, float width, float y)
		{
			var image = CreateImage(name, parent, new Color32(52, 65, 77, 255));
			image.raycastTarget = true;
			var center = new Vector2(0.5f, 0.5f);
			SetBounds(image.rectTransform, center, center, new Vector2(-width / 2f, y - 22),
				new Vector2(width / 2f, y + 22));

			var button = image.gameObject.AddComponent<Button>();
			button.targetGraphic = image;

			var label = CreateText("Label", button.transform, string.Empty, 18, readout.color);
			label.fontStyle = FontStyle.Bold;
			SetBounds(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			return button;
		}

		private static void SetUpgradeButton(Button button, string benefit, int cost, bool owned, bool canBuy)
		{
			string status = owned ? "Owned" : $"Cost {cost:N0}";
			button.GetComponentInChildren<Text>().text = $"{benefit}   ·   {status}";
			button.interactable = canBuy;
		}

		private Text CreateText(string name, Transform parent, string content, int fontSize, Color color,
			TextAnchor alignment = TextAnchor.MiddleCenter)
		{
			var label = new GameObject(name, typeof(RectTransform), typeof(Text));
			label.transform.SetParent(parent, false);
			var text = label.GetComponent<Text>();
			text.font = readout.font;
			text.fontSize = fontSize;
			text.alignment = alignment;
			text.color = color;
			text.raycastTarget = false;
			text.text = content;
			return text;
		}

		private static Image CreateImage(string name, Transform parent, Color32 color)
		{
			var element = new GameObject(name, typeof(RectTransform), typeof(Image));
			element.transform.SetParent(parent, false);
			var image = element.GetComponent<Image>();
			image.color = color;
			image.raycastTarget = false;
			return image;
		}

		private static void SetBounds(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax,
			Vector2 offsetMin, Vector2 offsetMax)
		{
			rect.anchorMin = anchorMin;
			rect.anchorMax = anchorMax;
			rect.offsetMin = offsetMin;
			rect.offsetMax = offsetMax;
		}
	}
}
