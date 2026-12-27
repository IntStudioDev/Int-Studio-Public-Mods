using TMPro;

using UnityEngine;

namespace MPW
{
	public class WarningWindow : Window
	{
		public string Text
		{
			get => _WindowType.GetPropertyValue<string>("Text", Behaviour);
			set => _WindowType.SetPropertyValue("Text", Behaviour, value);
		}
		public TextMeshProUGUI TextTMP;

		public override void Initialize(MonoBehaviour window)
		{
			base.Initialize(window);
			TextTMP = _WindowType.GetPropertyValue<TextMeshProUGUI>("TextTmp", Behaviour);
		}
	}
}
