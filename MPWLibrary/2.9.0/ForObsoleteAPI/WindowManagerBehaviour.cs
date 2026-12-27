using System;
using System.Collections;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MPW
{
	public static class WindowManagerBehaviour
	{
		private const string _TYPE_NAME = nameof(WindowManagerBehaviour);

		public static bool IsInitialized
		{
			get
			{
				try
				{
					return (bool)ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(IsInitialized));
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"MPW: obsolete api is not initialized yet: " + ex);
					return false;
				}
			}
		}

		public static Transform SelectedWindowTransform
		{
			get
			{
				try
				{
					return (Transform)ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(SelectedWindowTransform));
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					return null;
				}
			}
		}

		public static MonoBehaviour[] Windows
		{
			get
			{
				try
				{
					return (MonoBehaviour[])ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(Windows));
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					return Array.Empty<MonoBehaviour>();
				}
			}
		}

		public static Transform WindowsCanvas;
		public static Transform ContextMenuCanvas;

		public static RectTransform GridlWithMinimizedWindows;

		internal static void Initialize()
		{
			BackgroundItemLoader.Instance.StartCoroutine(UpdateCanvases());
		}
		private static IEnumerator UpdateCanvases()
		{
			int framesCount = 10;
			while (framesCount > 0)
			{
				framesCount--;

				WindowsCanvas = CanvasManager.WindowsCanvas;
				ContextMenuCanvas = CanvasManager.ContextMenuCanvas;

				yield return null;
			}
		}

		#region Creating windows (MPWAPI)
		public static (MonoBehaviour, RectTransform) CreateWindow(in string name = "New window", in Sprite icon = null)
		{
			(MonoBehaviour windowBeh, RectTransform viewport) = ((MonoBehaviour, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateWindow), new Type[2]
			{
				typeof(string),
				typeof(Sprite),
			}, name, icon);

			Window window = windowBeh.gameObject.AddComponent<Window>();
			window.Initialize(windowBeh);

			return (window, viewport);
		}
		public static (MonoBehaviour, RectTransform) CreateWarningWindow(in string name = "Warning", in Sprite icon = null, in string text = "")
		{
			(MonoBehaviour windowBeh, RectTransform viewport) = ((MonoBehaviour, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateWarningWindow), new Type[3]
			{
				typeof(string),
				typeof(Sprite),
				typeof(string),
			}, name, icon, text);

			WarningWindow window = windowBeh.gameObject.AddComponent<WarningWindow>();
			window.Initialize(windowBeh);

			return (window, viewport);
		}
		public static (MonoBehaviour, RectTransform) CreateWarningWindowWithButtons(in string name = "Warning", in Sprite icon = null, in string text = "", in UnityAction okAction = null)
		{
			(MonoBehaviour windowBeh, RectTransform viewport) = ((MonoBehaviour, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateWarningWindowWithButtons), new Type[4]
			{
				typeof(string),
				typeof(Sprite),
				typeof(string),
				typeof(UnityAction),
			}, name, icon, text, okAction);

			WarningWindow window = windowBeh.gameObject.AddComponent<WarningWindow>();
			window.Initialize(windowBeh);

			return (window, viewport);
		}
		public static (MonoBehaviour, RectTransform) CreateWarningWindowWithGroupOfButtons(in string name = "Warning", in Sprite icon = null, in string text = "", in (string, Sprite, UnityAction)[] buttons = null)
		{
			(MonoBehaviour windowBeh, RectTransform viewport) = ((MonoBehaviour, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateWarningWindowWithGroupOfButtons), new Type[4]
			{
				typeof(string),
				typeof(Sprite),
				typeof(string),
				typeof((string, Sprite, UnityAction)[]),
			}, name, icon, text, buttons);

			WarningWindow window = windowBeh.gameObject.AddComponent<WarningWindow>();
			window.Initialize(windowBeh);

			return (window, viewport);
		}
		public static (MonoBehaviour, RectTransform) CreateNormalWindow(in string name = "New window", in Sprite icon = null)
		{
			(MonoBehaviour windowBeh, RectTransform viewport) = ((MonoBehaviour, RectTransform))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateNormalWindow), new Type[2]
			{
				typeof(string),
				typeof(Sprite),
			}, name, icon);

			NormalWindow window = windowBeh.gameObject.AddComponent<NormalWindow>();
			window.Initialize(windowBeh);

			return (window, viewport);
		}

		public static (MonoBehaviour, MonoBehaviour) CreateColorPickerWindow(string name = "Color picker", Sprite icon = null, UnityAction<Color> colorSelected = null)
		{
			(MonoBehaviour windowBeh, MonoBehaviour pickerBeh) = ((MonoBehaviour, MonoBehaviour))ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(CreateColorPickerWindow), new Type[3]
			{
				typeof(string),
				typeof(Sprite),
				typeof(UnityAction<Color>),
			}, name, icon, colorSelected);

			WarningWindow window = windowBeh.gameObject.AddComponent<WarningWindow>();
			window.Initialize(windowBeh);

			return (window, pickerBeh);
		}
		#endregion

		public static Button AddTopRightButton(in MonoBehaviour window, in Sprite sprite, in Sprite highlightedSprite, in Sprite disabledSprite = null, in UnityAction buttonAction = null)
		{
			MonoBehaviour windowBeh = window is Window windowLayer ? windowLayer.Behaviour : window;
			
			return (Button)ObsoleteAPIBridge.InvokeStaticMethod(_TYPE_NAME, nameof(AddTopRightButton), new Type[5]
			{
				typeof(MonoBehaviour),
				typeof(Sprite),
				typeof(Sprite),
				typeof(Sprite),
				typeof(UnityAction),
			}, windowBeh, sprite, highlightedSprite, disabledSprite, buttonAction);
		}
	}
}