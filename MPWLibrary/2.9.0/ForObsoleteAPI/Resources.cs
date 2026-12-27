using System;

using UnityEngine;

namespace MPW
{
	public static class Resources
	{
		public static void Initialize()
		{
			Type resType = ObsoleteAPIBridge.GetType("MPW.Resources");
			Type spritesType = resType.GetNestedType(nameof(Sprites), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);

			Sprites.CloseButton =					(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.CloseButton));
			Sprites.CloseButtonHighlighted =		(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.CloseButtonHighlighted));
			Sprites.MinimizeButton =				(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.MinimizeButton));
			Sprites.MinimizeButtonHighlighted =		(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.MinimizeButtonHighlighted));
			Sprites.BackButton =					(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.BackButton));
			Sprites.BackButtonHighlighted =			(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.BackButtonHighlighted));
			Sprites.BackButtonDisabled =			(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.BackButtonDisabled));
			Sprites.None =							(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.None));
			Sprites.Warning =						(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.Warning));
			Sprites.Checkbox =						(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.Checkbox));
			Sprites.CheckboxToggle =				(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.CheckboxToggle));
			Sprites.Button =						(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.Button));
			Sprites.Confirm =						(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.Confirm));
			Sprites.CollapseButton =				(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.CollapseButton));
			Sprites.CollapseListButtonHighlighted =	(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.CollapseListButtonHighlighted));
			Sprites.MPWSettingsIcon =				(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.MPWSettingsIcon));
			Sprites.SettingsIcon =					(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.SettingsIcon));
			Sprites.InfoIcon =						(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.InfoIcon));
			Sprites.ChangelogIcon =					(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.ChangelogIcon));
			Sprites.ColorPickerIcon =				(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.ColorPickerIcon));
			Sprites.MPWMenuIcon =					(Sprite)ObsoleteAPIBridge.GetStaticField(spritesType, nameof(Sprites.MPWMenuIcon));

		}


		public static class Sprites
		{
			public static Sprite CloseButton;
			public static Sprite CloseButtonHighlighted;

			public static Sprite MinimizeButton;
			public static Sprite MinimizeButtonHighlighted;

			public static Sprite BackButton;
			public static Sprite BackButtonHighlighted;
			public static Sprite BackButtonDisabled;

			public static Sprite None;
			public static Sprite Warning;

			public static Sprite Checkbox;
			public static Sprite CheckboxToggle;
			public static Sprite Button;
			public static Sprite Confirm;
			public static Sprite CollapseButton;
			public static Sprite CollapseListButtonHighlighted;

			public static Sprite MPWSettingsIcon;
			public static Sprite SettingsIcon;
			public static Sprite InfoIcon;
			public static Sprite ChangelogIcon;
			public static Sprite ColorPickerIcon;

			public static Sprite MPWMenuIcon;
		}
	}
}
