using UnityEngine;

namespace MPW
{
	public static class CanvasManager
	{
		public static RectTransform WindowsCanvas => (RectTransform)ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(WindowsCanvas));
		public static RectTransform ContextMenuCanvas => (RectTransform)ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(ContextMenuCanvas));
		public static RectTransform WorldCanvas => (RectTransform)ObsoleteAPIBridge.GetStaticProperty(_TYPE_NAME, nameof(WorldCanvas));

		private const string _TYPE_NAME = nameof(CanvasManager);
	}
}
