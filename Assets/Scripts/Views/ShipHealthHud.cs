using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Views
{
	public class ShipHealthHud
	{
		private readonly GameObject root;
		private readonly Text readout;
		private readonly Text rateReadout;
		private readonly Image fill;

		public ShipHealthHud(Scene scene)
		{
			root = new GameObject("Ship HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
			if (root.scene != scene)
				SceneManager.MoveGameObjectToScene(root, scene);
			root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
			var scaler = root.GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1280, 720);
			scaler.matchWidthOrHeight = 0.5f;

			var panel = CreateImage("Ship HP Panel", root.transform, new Color32(17, 24, 31, 240));
			var topLeft = new Vector2(0, 1);
			var panelRect = panel.rectTransform;
			panelRect.anchorMin = topLeft;
			panelRect.anchorMax = topLeft;
			panelRect.pivot = topLeft;
			panelRect.anchoredPosition = new Vector2(16, -16);
			panelRect.sizeDelta = new Vector2(280, 62);

			var label = new GameObject("Ship HP Readout", typeof(RectTransform), typeof(Text));
			label.transform.SetParent(panel.transform, false);
			readout = label.GetComponent<Text>();
			readout.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			readout.fontSize = 18;
			readout.fontStyle = FontStyle.Bold;
			readout.alignment = TextAnchor.MiddleLeft;
			readout.color = new Color32(240, 246, 250, 255);
			readout.raycastTarget = false;
			SetBounds(readout.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f),
				new Vector2(12, 0), new Vector2(-92, 22));

			var rateLabel = new GameObject("Ship HP Rate", typeof(RectTransform), typeof(Text));
			rateLabel.transform.SetParent(panel.transform, false);
			rateReadout = rateLabel.GetComponent<Text>();
			rateReadout.font = readout.font;
			rateReadout.fontSize = 16;
			rateReadout.alignment = TextAnchor.MiddleRight;
			rateReadout.color = new Color32(193, 207, 219, 255);
			rateReadout.raycastTarget = false;
			var rightCenter = new Vector2(1, 0.5f);
			SetBounds(rateReadout.rectTransform, rightCenter, rightCenter,
				new Vector2(-88, 0), new Vector2(-12, 22));

			var track = CreateImage("Ship HP Track", panel.transform, new Color32(52, 65, 77, 255));
			SetBounds(track.rectTransform, Vector2.zero, Vector2.right,
				new Vector2(12, 12), new Vector2(-12, 22));

			fill = CreateImage("Ship HP Fill", track.transform, new Color32(86, 220, 164, 255));
			SetBounds(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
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

		public void ShowRunResult(bool extracted, UnityAction restartRun)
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
				? "<size=42><b>Extraction Successful</b></size>\nYou made it back to the ship"
				: "<size=42><b>Game Over</b></size>\nShip destroyed";
			var message = CreateCenteredText("Run Result Message", screen.transform, result, 22, readout.color);
			SetBounds(message.rectTransform, Vector2.zero, Vector2.one,
				new Vector2(16, 80), new Vector2(-16, -16));

			var buttonImage = CreateImage("Restart Button", screen.transform, new Color32(86, 220, 164, 255));
			buttonImage.raycastTarget = true;
			var center = new Vector2(0.5f, 0.5f);
			SetBounds(buttonImage.rectTransform, center, center, new Vector2(-88, -68), new Vector2(88, -20));
			var button = buttonImage.gameObject.AddComponent<Button>();
			button.targetGraphic = buttonImage;
			button.onClick.AddListener(() =>
			{
				button.interactable = false;
				restartRun();
			});

			var label = CreateCenteredText("Restart Label", button.transform, "Restart", 20, screen.color);
			label.fontStyle = FontStyle.Bold;
			SetBounds(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
			button.Select();
		}

		public void Destroy()
		{
			Object.Destroy(root);
		}

		private Text CreateCenteredText(string name, Transform parent, string content, int fontSize, Color color)
		{
			var label = new GameObject(name, typeof(RectTransform), typeof(Text));
			label.transform.SetParent(parent, false);
			var text = label.GetComponent<Text>();
			text.font = readout.font;
			text.fontSize = fontSize;
			text.alignment = TextAnchor.MiddleCenter;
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
