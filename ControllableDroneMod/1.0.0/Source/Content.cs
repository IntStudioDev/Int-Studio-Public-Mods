using System.Collections.Generic;
using UnityEngine;

namespace DroneMod {
	public static class Content {
		private static Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
		private static Dictionary<string, AudioClip> sounds = new Dictionary<string, AudioClip>();

		public static Sprite GetSprite(string key) => sprites.TryGetValue(key, out var sprite) ? sprite : null;
		public static AudioClip GetSound(string key) => sounds.TryGetValue(key, out var texture) ? texture : null;

		internal static void Load() {
			loadSprite("battery");
			loadSprite("body");
			loadSprite("box");
			loadSprite("propeller");
			loadSprite("stick");
			loadSprite("taker");
			loadSprite("dronegun");
			loadSound("loop");

			void loadSprite(string file) {
				var sprite = ModAPI.LoadSprite($"Content/Sprites/{file}.png");
				sprites.Add(file, sprite);
			}

			void loadSound(string file) {
				var sound = ModAPI.LoadSound($"Content/Sounds/{file}.mp3");
				sounds.Add(file, sound);
			}
		}
	}

}