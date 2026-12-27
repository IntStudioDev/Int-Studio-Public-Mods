using System;
using System.Linq;

using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MPW
{
	public static class MPWUIBuilder
	{
		private const string _TYPE_NAME = nameof(MPWUIBuilder);

		public static void Blip() => ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(Blip), Array.Empty<Type>());


		public static ScrollRect CreateScrollRect(in Transform parent)
		{
			#region ScrollRect (scrolling objects using a mouse wheel)
			ScrollRect scrollRect = parent.gameObject.AddComponent<ScrollRect>();
			scrollRect.movementType = ScrollRect.MovementType.Clamped;
			scrollRect.scrollSensitivity = 20f;
			scrollRect.horizontal = false;
			scrollRect.inertia = false;

			scrollRect.viewport = (RectTransform)parent;
			#endregion

			#region Scrollbar
			GameObject scrollBarObject = new GameObject("Scrollbar")
			{
				layer = 5,
			};
			scrollBarObject.transform.SetParent(parent);
			scrollBarObject.AddComponent<CanvasRenderer>();

			scrollBarObject.AddComponent<LayoutElement>().ignoreLayout = true;

			Scrollbar scrollbar = scrollBarObject.AddComponent<Scrollbar>();
			scrollbar.direction = Scrollbar.Direction.BottomToTop;
			scrollbar.transition = Selectable.Transition.ColorTint;
			scrollbar.colors = new ColorBlock
			{
				colorMultiplier = 1f,
				normalColor = new Color(0.7f, 0.7f, 0.7f, 1f),
				highlightedColor = new Color(0.8f, 0.8f, 0.8f, 1f),
				pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f),
				selectedColor = new Color(0.8f, 0.8f, 0.8f, 1f),
				disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f)
			};

			scrollRect.verticalScrollbar = scrollbar;

			Image scrollBarImage = scrollBarObject.AddComponent<Image>();
			scrollBarImage.color = new Color(0.3f, 0.3f, 0.3f, 0.1f);  //!

			RectTransform scrollBarRectTransform = scrollBarImage.rectTransform;
			scrollBarRectTransform.localScale = Vector3.one;
			scrollBarRectTransform.pivot = new Vector2(1f, 0.5f);
			scrollBarRectTransform.anchorMin = new Vector2(1f, 0f);
			scrollBarRectTransform.anchorMax = new Vector2(1f, 1f);

			scrollBarRectTransform.sizeDelta = Vector2.zero;
			scrollBarRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 10f);
			scrollBarRectTransform.anchoredPosition = Vector2.zero;
			#endregion

			#region Sliding Area
			GameObject slidingArea = new GameObject("Sliding Area")
			{
				layer = 5,
			};
			slidingArea.transform.SetParent(scrollBarRectTransform);

			RectTransform slidingAreaRectTransform = slidingArea.AddComponent<RectTransform>();
			slidingAreaRectTransform.localScale = Vector3.one;
			slidingAreaRectTransform.pivot = new Vector2(1f, 0.5f);
			slidingAreaRectTransform.anchorMin = new Vector2(0f, 0f);
			slidingAreaRectTransform.anchorMax = new Vector2(1f, 1f);
	
			slidingAreaRectTransform.sizeDelta = Vector2.zero;
			slidingAreaRectTransform.anchoredPosition = Vector2.zero;
			#endregion

			#region Handle
			GameObject handle = new GameObject("Handle")
			{
				layer = 5,
			};
			handle.transform.SetParent(slidingAreaRectTransform);
			handle.AddComponent<CanvasRenderer>();

			Image handleImage = handle.AddComponent<Image>();
			//handleImage.sprite = MPWResources.Sprites.Button;  //!
			scrollbar.image = handleImage;
			scrollbar.targetGraphic = handleImage;

			RectTransform handleRectTransform = handleImage.rectTransform;
			handleRectTransform.localScale = Vector3.one;
			handleRectTransform.pivot = new Vector2(0.5f, 0.5f);
			handleRectTransform.anchorMin = new Vector2(0f, 0f);
			handleRectTransform.anchorMax = new Vector2(1f, 1f);

			handleRectTransform.sizeDelta = Vector2.zero;
			handleRectTransform.anchoredPosition = Vector2.zero;

			scrollbar.handleRect = handleRectTransform;
			#endregion

			return scrollRect;
		}

		public static (RectTransform, Button) CreateAdvancedButton(in Transform parent, in string text = null, in Sprite icon = null, in UnityAction buttonAction = null)
		{
			return ((RectTransform, Button))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateAdvancedButton), new Type[4]
			{
				typeof(Transform),
				typeof(string),
				typeof(Sprite),
				typeof(UnityAction),
			}, parent, text, icon, buttonAction);
		}
		public static (RectTransform, UnityEngine.UI.Toggle) CreateCheckbox(in Transform parent, in Vector2 size, UnityAction<bool> buttonAction = null)
		{
			return ((RectTransform, UnityEngine.UI.Toggle))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateCheckbox), new Type[3]
			{
				typeof(Transform),
				typeof(Vector2),
				typeof(UnityAction<bool>),
			}, parent, size, buttonAction);
		}
		public static (RectTransform, TMP_InputField) CreateInputField(in Transform parent, in Vector2 size)
		{
			return ((RectTransform, TMP_InputField))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateInputField), new Type[2]
			{
				typeof(Transform),
				typeof(Vector2),
			}, parent, size);
		}

		public static MonoBehaviour CreateColorPicker(Transform parent)
		{
			return (MonoBehaviour)ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateColorPicker), new Type[1]
			{
				typeof(Transform),
			}, parent);
		}

		public static RectTransform CreateSettings<TController, TSettings>(in Transform parent, TSettings settings)
			where TController : class
			where TSettings : class
		{
			return (RectTransform)ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateSettings), new Type[4]
			{
				typeof(Type),
				typeof(Type),
				typeof(Transform),
				typeof(object),
			}, typeof(TController), typeof(TSettings), parent, settings);
		}
		public static RectTransform CreateChangelog(in Transform parent, in (string, Color, string[])[] changelog)
		{
			return (RectTransform)ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateChangelog), new Type[2]
			{
				typeof(Transform),
				typeof((string, Color, string[])[]),
			}, parent, changelog);
		}
		public static RectTransform CreateChangelogWhiteLines(in Transform parent, in (string, string[])[] changelog) => CreateChangelog(parent, changelog.Select(((string, string[]) category) => (category.Item1, Color.white, category.Item2)).ToArray());

		public static (RectTransform, RectTransform) CreateInfo(in Transform parent, in (string, (string, Sprite, bool, string)[])[] categorysTuple, Action<(string, Sprite, bool, string)> onButtonPressed)
		{
			return ((RectTransform, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateInfo), new Type[3]
			{
				typeof(Transform),
				typeof((string, (string, Sprite, bool, string)[])[]),
				typeof(Action<(string, Sprite, bool, string)>),
			}, parent, categorysTuple, onButtonPressed);
		}
		public static (RectTransform, RectTransform) CreateInfoAndOpenButton(in Transform parent,
			in (string, string) buttonPath,
			in (string, (string, Sprite, bool, string)[])[] categorysTuple,
			Action<(string, Sprite, bool, string)> onButtonPressed)
		{
			return ((RectTransform, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateInfoAndOpenButton), new Type[4]
			{
				typeof(Transform),
				typeof((string, string)),
				typeof((string, (string, Sprite, bool, string)[])[]),
				typeof(Action<(string, Sprite, bool, string)>),
			}, parent, buttonPath, categorysTuple, onButtonPressed);
		}
	}
}