using System;

using UnityEngine;
using UnityEngine.Events;

namespace MPW
{
	public class NormalWindow : Window
	{
		public bool Minimized
		{
			get => _WindowType.GetPropertyValue<bool>("IsMinimized", Behaviour); 
			set => _WindowType.SetPropertyValue("IsMinimized", Behaviour, value);
		}
		public UnityEvent<bool> OnMinimized = new UnityEvent<bool>();

		public MonoBehaviour MinimizedWindowButton;

		public override void Initialize(MonoBehaviour window)
		{
			base.Initialize(window);
			MinimizedWindowButton = _WindowType.GetPropertyValue<object>("MinimizedButton", Behaviour) as MonoBehaviour;


			Debug.Log("Add minimized event listener...");
			ObsoleteAPIBridge.InvokeStaticMethod("WindowManagerBehaviour", "AddMinimizeEventListener", new Type[2]
			{
				typeof(MonoBehaviour),
				typeof(Action<bool>),
			}, Behaviour, (Action<bool>)OnMinimizedHandler);
		}

		private void OnMinimizedHandler(bool value)
		{
			try
			{
				OnMinimized.Invoke(value);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to invoke {nameof(OnMinimized)} event: {ex}");
			}
		}
	}
}
