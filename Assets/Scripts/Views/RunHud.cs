using System;
using System.Collections.Generic;
using Domain;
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
		private Text treeBalance;
		private GameObject runResultScreen;
		private readonly Dictionary<TechUpgrade, (Button Button, Text Label)> techButtons = new();
		private readonly List<(Image Line, TechUpgrade Prerequisite, TechNode Target)> techLinks = new();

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

		public void ShowRunResult(bool extracted, int payout, UnityAction restartRun, Action<TechUpgrade> buyTech)
		{
			PrepareResultInput();
			var screen = CreateImage("Run Result Screen", root.transform, new Color32(17, 24, 31, 255));
			runResultScreen = screen.gameObject;
			SetBounds(screen.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

			string result = extracted
				? $"<size=34><b>Extraction Successful</b></size>\nPayout +{payout:N0}"
				: "<size=34><b>Game Over</b></size>\nShip destroyed";
			var message = CreateText("Run Result Message", screen.transform, result, 20, readout.color);
			PlaceRect(message.rectTransform, new Vector2(0, 273), new Vector2(600, 86));

			treeBalance = CreateText("Tree Balance", screen.transform, string.Empty, 22, readout.color);
			treeBalance.fontStyle = FontStyle.Bold;
			PlaceRect(treeBalance.rectTransform, new Vector2(464, 273), new Vector2(232, 46));

			foreach (var node in TechTree.Nodes)
			{
				if (node.Prerequisites == TechUpgrade.None)
					CreateTechLink(screen.transform, TechUpgrade.None, node);

				foreach (var prerequisite in TechTree.Nodes)
				{
					if ((node.Prerequisites & prerequisite.Upgrade) != 0)
						CreateTechLink(screen.transform, prerequisite.Upgrade, node);
				}
			}

			var hub = CreateImage("Tech Tree Hub", screen.transform, new Color32(56, 70, 85, 255));
			PlaceRect(hub.rectTransform, GetTechPosition(TechUpgrade.None), new Vector2(156, 56));
			var heading = CreateText("Heading", hub.transform, "<b>TECH TREE</b>", 21, readout.color);
			SetBounds(heading.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

			foreach (var node in TechTree.Nodes)
			{
				var size = node.Upgrade == TechUpgrade.Ultimate ? new Vector2(220, 78) : new Vector2(188, 74);
				var button = CreateResultButton(node.Upgrade.ToString(), screen.transform, GetTechPosition(node.Upgrade),
					size);
				button.onClick.AddListener(() => buyTech(node.Upgrade));
				techButtons.Add(node.Upgrade, (button, button.GetComponentInChildren<Text>()));
			}

			var restart = CreateResultButton("Restart", screen.transform, new Vector2(464, -290), new Vector2(176, 44));
			restart.image.color = new Color32(86, 220, 164, 255);
			var restartLabel = restart.GetComponentInChildren<Text>();
			restartLabel.text = "Restart";
			restartLabel.color = screen.color;
			restart.onClick.AddListener(() =>
			{
				restart.interactable = false;
				foreach (var tech in techButtons.Values)
					tech.Button.interactable = false;
				restartRun();
			});
			restart.Select();
		}

		public void UpdateTechTree(GamestateModel progress)
		{
			treeBalance.text = $"Balance {progress.Balance:N0}";
			foreach (var node in TechTree.Nodes)
			{
				var widgets = techButtons[node.Upgrade];
				bool owned = progress.HasTech(node.Upgrade);
				bool unlocked = progress.HasTech(node.Prerequisites);
				bool affordable = progress.Balance >= node.Cost;
				string status = owned ? "Owned" : unlocked ? $"{node.Cost} money" : $"{node.Cost} money · Locked";
				string title = GetBranchName(node.Branch);
				if (node.Upgrade != TechUpgrade.Ultimate)
				{
					string tier = node.Tier == 1 ? "I" : node.Tier == 2 ? "II" : "III";
					title += $" {tier}";
				}

				string benefit = node.Branch switch
				{
					TechBranch.Ship => $"+{node.Bonus} max HP",
					TechBranch.Ultimate => "Win the game",
					_ => $"+{node.Bonus}% speed"
				};
				widgets.Label.text = $"<b>{title}</b>\n<size=15>{benefit}\n{status}</size>";
				widgets.Label.color = unlocked ? readout.color : new Color32(163, 180, 193, 255);
				widgets.Button.interactable = unlocked && affordable && !owned;
				widgets.Button.image.color = Color.Lerp(new Color32(35, 44, 54, 255), GetBranchColor(node.Branch),
					owned ? 0.55f : unlocked ? 0.23f : 0.06f);
			}

			foreach (var link in techLinks)
			{
				float strength = progress.HasTech(link.Target.Upgrade) ? 0.85f
					: progress.HasTech(link.Prerequisite) ? 0.45f : 0.15f;
				link.Line.color = Color.Lerp(new Color32(29, 42, 54, 255), GetBranchColor(link.Target.Branch), strength);
			}
		}

		public void ShowVictory(int balance, UnityAction startNewGame)
		{
			PrepareResultInput();
			if (runResultScreen != null)
				runResultScreen.SetActive(false);

			var screen = CreateImage("Victory Screen", root.transform, new Color32(17, 24, 31, 255));
			SetBounds(screen.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			var title = CreateText("Victory Heading", screen.transform, "<b>Victory</b>", 52,
				GetBranchColor(TechBranch.Ultimate));
			PlaceRect(title.rectTransform, new Vector2(0, 47), new Vector2(430, 80));
			var message = CreateText("Victory Message", screen.transform,
				$"Ultimate upgrade purchased\nBalance {balance:N0}", 22, readout.color);
			PlaceRect(message.rectTransform, new Vector2(0, -26), new Vector2(430, 72));

			var newGame = CreateResultButton("New Game", screen.transform, new Vector2(0, -100), new Vector2(176, 44));
			newGame.image.color = GetBranchColor(TechBranch.Ultimate);
			var label = newGame.GetComponentInChildren<Text>();
			label.text = "New Game";
			label.color = screen.color;
			newGame.onClick.AddListener(() =>
			{
				newGame.interactable = false;
				startNewGame();
			});
			newGame.Select();
		}

		public void Destroy()
		{
			UnityEngine.Object.Destroy(root);
		}

		private void PrepareResultInput()
		{
			root.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
			if (!root.TryGetComponent<GraphicRaycaster>(out _))
				root.AddComponent<GraphicRaycaster>();

			if (EventSystem.current == null)
			{
				root.AddComponent<EventSystem>();
				root.AddComponent<InputSystemUIInputModule>();
			}
		}

		private Button CreateResultButton(string name, Transform parent, Vector2 position, Vector2 size)
		{
			var image = CreateImage(name, parent, new Color32(52, 65, 77, 255));
			image.raycastTarget = true;
			PlaceRect(image.rectTransform, position, size);

			var button = image.gameObject.AddComponent<Button>();
			button.targetGraphic = image;

			var label = CreateText("Label", button.transform, string.Empty, 18, readout.color);
			SetBounds(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			return button;
		}

		private void CreateTechLink(Transform parent, TechUpgrade prerequisite, TechNode target)
		{
			Vector2 start = GetTechPosition(prerequisite);
			Vector2 end = GetTechPosition(target.Upgrade);
			Vector2 direction = end - start;
			var line = CreateImage("Tech Link", parent, Color.white);
			PlaceRect(line.rectTransform, (start + end) / 2f, new Vector2(direction.magnitude, 3));
			line.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
			techLinks.Add((line, prerequisite, target));
		}

		private static Vector2 GetTechPosition(TechUpgrade upgrade) => upgrade switch
		{
			TechUpgrade.DrillI => new Vector2(-215, 119),
			TechUpgrade.DrillII => new Vector2(-425, 164),
			TechUpgrade.DrillIII => new Vector2(-464, -64),
			TechUpgrade.ShipI => new Vector2(215, 119),
			TechUpgrade.ShipII => new Vector2(425, 164),
			TechUpgrade.ShipIII => new Vector2(464, -64),
			TechUpgrade.MovementI => new Vector2(0, -50),
			TechUpgrade.MovementII => new Vector2(0, -132),
			TechUpgrade.MovementIII => new Vector2(0, -214),
			TechUpgrade.Ultimate => new Vector2(0, -306),
			_ => new Vector2(0, 62)
		};

		private static string GetBranchName(TechBranch branch) => branch switch
		{
			TechBranch.Drill => "Drill Speed",
			TechBranch.Ship => "Ship HP",
			TechBranch.Ultimate => "Ultimate Upgrade",
			_ => "Movement Speed"
		};

		private static Color32 GetBranchColor(TechBranch branch) => branch switch
		{
			TechBranch.Drill => new Color32(247, 177, 88, 255),
			TechBranch.Ship => new Color32(86, 220, 164, 255),
			TechBranch.Ultimate => new Color32(255, 215, 120, 255),
			_ => new Color32(108, 176, 255, 255)
		};

		private static void PlaceRect(RectTransform rect, Vector2 position, Vector2 size)
		{
			var center = new Vector2(0.5f, 0.5f);
			SetBounds(rect, center, center, position - size / 2f, position + size / 2f);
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
