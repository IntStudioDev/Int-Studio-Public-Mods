using UnityEngine;

namespace DroneMod {
	public static class Entrypoint {
		internal static readonly int layerMask = LayerMask.GetMask("Objects", "CollidingDebris");

		public static void OnLoad() {
			Content.Load();

			ModAPI.RegisterInput("Drone: Move up", "droneMoveUp", KeyCode.I);
			ModAPI.RegisterInput("Drone: Move down", "droneMoveDown", KeyCode.K);
			ModAPI.RegisterInput("Drone: Move left", "droneMoveLeft", KeyCode.J);
			ModAPI.RegisterInput("Drone: Move right", "droneMoveRight", KeyCode.L);
			ModAPI.RegisterInput("Drone: Attach/Dettach", "droneAttach", KeyCode.U);
			ModAPI.RegisterInput("Drone: Activate attached object", "droneActivate", KeyCode.Semicolon);
		}

		public static void Main() {
			ModAPI.OnWireCreated += (o, e) => {
				if (e.TryGetComponent(out Drone drone)) {
					drone.AddWire(e);
				} else if (e.untypedJoint.connectedBody && e.untypedJoint.connectedBody.TryGetComponent(out drone)) {
					drone.AddWire(e);
				}
			};

			ModAPI.Register(new Modification() {
				OriginalItem = ModAPI.FindSpawnable("Brick"),
				NameOverride = "Combat drone [CCDINT]",
				DescriptionOverride = "Controlled Combat drone. You can gradually loosen the motors with a special device\nMove up: <color=yellow>I</color>. Move down: <color=yellow>K</color>. Move left: <color=yellow>J</color>. Move right: <color=yellow>L</color>\nAttach/Dettach: <color=yellow>U</color>. Activate attached object: <color=yellow>;</color>.",
				CategoryOverride = ModAPI.FindCategory("Vehicles"),
				NameToOrderByOverride = "!Drone",
				ThumbnailOverride = ModAPI.LoadSprite("Content/Sprites/drone_thumb.png"),
				AfterSpawn = gameObject => {
					foreach (var c in gameObject.GetComponents<Collider2D>()) {
						Object.Destroy(c);
					}

					gameObject.AddComponent<PolygonCollider2D>().SetPath(0, new[] {
						new Vector2(-0.2971497f, 0.06652103f),
						new Vector2(-0.2135227f, -0.04904015f),
						new Vector2(-0.0925613f, -0.0760975f),
						new Vector2(0.0925613f, -0.0760975f),
						new Vector2(0.2135227f, -0.04904015f),
						new Vector2(0.2971497f, 0.06652103f)
					});

					var renderer = gameObject.GetComponent<SpriteRenderer>();
					renderer.sortingOrder = 1;
					renderer.sprite = Content.GetSprite("body");

					createPart("battery", new Vector2(0f, 0.007200549f), Vector2.one, 0f, "battery", 0);
					createPart("stick_0", new Vector2(0f, 0.00837f), new Vector2(1f, 0.8616406f), 0f, "stick", 1);
					createPart("stick_1", new Vector2(-0.2f, 0.0101f), Vector2.one, 0f, "stick", 1);
					createPart("stick_2", new Vector2(0.2f, 0.01010055f), Vector2.one, 0f, "stick", 1);
					createPart("stick_3", new Vector2(-0.1212f, -0.0332f), new Vector2(0.70832f, 0.8616406f), 45f, "stick", 1);
					createPart("stick_4", new Vector2(0f, -0.0651f), new Vector2(0.70832f, 1.64f), 90f, "stick", 1);
					createPart("stick_5", new Vector2(0.1212f, -0.0332f), new Vector2(0.70832f, 0.8616406f), -45f, "stick", 1);
					createPart("box_0", new Vector2(-0.2f, -0.002f), Vector2.one, 0f, "box", 0);
					createPart("box_1", new Vector2(0.2f, -0.002f), Vector2.one, 0f, "box", 0);
					createPart("taker_0", new Vector2(-0.0701f, -0.07889f), new Vector2(0.2946875f, 0.9501082f), 0f, "taker", 1);
					createPart("taker_1", new Vector2(0.0701f, -0.07889f), new Vector2(0.2946875f, 0.9501082f), 0f, "taker", 1);
					createPart("taker_2", new Vector2(0f, -0.0847f), new Vector2(4.978958f, 0.3014787f), 0f, "taker", 1);

					var drone = gameObject.GetOrAddComponent<Drone>();
					drone.phys = gameObject.GetComponent<PhysicalBehaviour>();
					drone.phys.Properties = ModAPI.FindPhysicalProperties("Metal");
					drone.phys.TrueInitialMass = drone.phys.InitialMass = drone.phys.rigidbody.mass = 0.25f;
					drone.propellers = new[] {
						createPart("propeller_0", new Vector2(-0.2f, 0.0452f), new Vector2(0.9f, 0.625f), 0f, "propeller", 0),
						 createPart("propeller_1", new Vector2(0.2f, 0.0452f), new Vector2(0.9f, 0.625f), 0f, "propeller", 0)
					};
					drone.audioSource = gameObject.AddComponent<AudioSource>();
					drone.audioSource.clip = Content.GetSound("loop");
					drone.audioSource.loop = true;
					drone.audioSource.spatialBlend = 1f;
					drone.audioSource.minDistance = 10f;
					drone.audioSource.maxDistance = 100f;
					drone.audioSource.Play();
					drone.machinery = gameObject.GetOrAddComponent<DamagableMachineryBehaviour>();
					drone.machinery.ExplosionDamageMultiplier = 1f;
					drone.machinery.FirearmDamageMultiplier = 1f;
					drone.machinery.BreakDamage = 10f;
					drone.machinery.Waterproof = false;
					drone.machinery.BehavioursToToggle = new MonoBehaviour[0];
					drone.machinery.GameObjectsToToggle = new GameObject[0];

					Transform createPart(string name, Vector2 position, Vector2 scale, float rotation, string sprite, int sortingOrder) {
						var o = new GameObject(name, typeof(Optout));
						o.transform.SetParent(gameObject.transform);
						o.transform.localPosition = position;
						o.transform.localScale = scale;
						o.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);
						var r = o.AddComponent<SpriteRenderer>();
						r.sprite = Content.GetSprite(sprite);
						r.sortingOrder = sortingOrder;
						return o.transform;
					}
				}
			});

			ModAPI.Register(new Modification() {
				OriginalItem = ModAPI.FindSpawnable("Brick"),
				NameOverride = "Anti-drone gun [CCDINT]",
				DescriptionOverride = "Activate and hover the drone to weaken its motors posthaste",
				CategoryOverride = ModAPI.FindCategory("Firearms"),
				NameToOrderByOverride = "!DroneGun",
				ThumbnailOverride = ModAPI.LoadSprite("Content/Sprites/dronegun_thumb.png"),
				AfterSpawn = gameObject => {
					foreach (var c in gameObject.GetComponents<Collider2D>()) {
						Object.Destroy(c);
					}

					gameObject.AddComponent<PolygonCollider2D>().SetPath(0, new[] {
						new Vector2(0.1056072f, 0.2266739f),
						new Vector2(-0.07168245f, 0.1738244f),
						new Vector2(-0.2464759f, 0.2276984f),
						new Vector2(-0.5915595f, 0.1408923f),
						new Vector2(-0.5851342f, -0.05853517f),
						new Vector2(-0.4044589f, -0.0585417f),
						new Vector2(-0.3432635f, -0.2278855f),
						new Vector2(-0.1170558f, -0.03465036f),
						new Vector2(0.1094556f, -0.2287134f),
						new Vector2(0.2454276f, -0.05710997f),
						new Vector2(0.5857143f, -0.03181333f),
						new Vector2(0.5882892f, 0.1745005f)
					});

					var renderer = gameObject.GetComponent<SpriteRenderer>();
					renderer.sprite = Content.GetSprite("dronegun");

					var line = gameObject.AddComponent<LineRenderer>();
					line.material = new Material(Shader.Find("Sprites/Default"));
					line.startWidth = 0.035f;
					line.endWidth = 0.035f;
					line.enabled = false;

					gameObject.GetOrAddComponent<DroneGun>().line = line;
				}
			});
		}
	}
}