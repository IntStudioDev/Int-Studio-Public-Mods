using System;
using System.Reflection;

using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MPW
{
	/// <summary>
	/// Component for compatibility with the old window API.
	/// </summary>
	public class Window : MonoBehaviour
	{
		public string Name
		{
			get => _WindowType.GetPropertyValue<string>("Name", Behaviour);
			set => _WindowType.SetPropertyValue("Name", Behaviour, value);
		}

		public Sprite Icon
		{
			get => _WindowType.GetPropertyValue<Sprite>("Icon", Behaviour);
			set => _WindowType.SetPropertyValue("Icon", Behaviour, value);
		}
		
		public TextMeshProUGUI TitleTMP;
		public Image IconImage;

		/// <summary>
		/// <see cref="RectTransform"/> an object with a <see cref="HorizontalLayoutGroup"/> with buttons, which is located in the upper right corner of the window.
		/// </summary>
		public RectTransform TopRightButtonsGroupRectTransform;

		/// <summary>
		/// <see cref="RectTransform"/> an object with a <see cref="RectMask2D"/>.
		/// </summary>
		public RectTransform Viewport;

		/// <summary>
		/// Called before the window closes.
		/// </summary>
		public UnityEvent OnClose = new UnityEvent();

		/// <summary>
		/// Window protection from closing.
		/// </summary>
		/// <remarks>
		/// Is an <see langword="enum"/> with a [<see cref="FlagsAttribute"/>].
		/// <br/>
		/// <b>Existing protection:</b> <br/>
		/// None = 0 <br/>
		///	AfterMapChange = 1 <br/>
		///	Always = 2 <br/>
		/// </remarks>
		public sbyte CurrentCloseProtection;
		
		/// <summary> Window behaviour. </summary>
		public MonoBehaviour Behaviour;
		
		protected Type _WindowType;

		public virtual void Initialize(MonoBehaviour window)
		{
			Behaviour = window;
			_WindowType = window.GetType();

			TitleTMP = _WindowType.GetPropertyValue<TextMeshProUGUI>("NameTmp", Behaviour);
			IconImage = _WindowType.GetPropertyValue<Image>("IconImage", Behaviour);
			TopRightButtonsGroupRectTransform = _WindowType.GetPropertyValue<RectTransform>("DraggablePanelButtonsContainer", Behaviour);

			Viewport = _WindowType.GetPropertyValue<RectTransform>("Viewport", Behaviour);
			//CurrentCloseProtection = _WindowType.GetPropertyValue<sbyte>("CloseProtection", _Behaviour);

			Debug.Log("Add close event listener...");
			ObsoleteAPIBridge.InvokeStaticMethod("WindowManagerBehaviour", "AddCloseEventListener", new Type[2]
			{
				typeof(MonoBehaviour),
				typeof(Action),
			}, Behaviour, (Action)CloseEventHandler);
		}

		public void SetSize(Vector2 size) => _WindowType.SetPropertyValue("Size", Behaviour, size);
		public virtual void Close() => _WindowType.InvokeMethod("Close", Behaviour);

		private void CloseEventHandler()
		{
			try
			{
				OnClose.Invoke();
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to invoke {nameof(OnClose)} event: {ex}");
			}
		}
	}
}
