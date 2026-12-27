using UnityEngine;
using static FunLittleGames.Linkage.Linkage;

namespace DroneMod {
	public class DroneGun : MonoBehaviour, Messages.IUse {
		internal const float maxDistance = 500f;
		internal static readonly Vector2 offset = new Vector2(0.6f, 0.085f);

		private static RaycastHit2D[] buffer = new RaycastHit2D[16];

		[SkipSerialisation] public LineRenderer line;
		public bool activated;

		private Vector3 startPoint, endPoint;

		public void Use(ActivationPropagation activation) {
			activated = !activated;
			line.enabled = activated;
		}
		
		private void Start() => line.enabled = activated;

		private void Update() {
			if (activated) {
				startPoint = transform.TransformPoint(offset);
				endPoint = transform.TransformPoint(new Vector3(offset.x + maxDistance, offset.y));
				line.SetPosition(0, startPoint);
				line.SetPosition(1, endPoint);
				var color = Color.Lerp(new Color(0.25f, 0.25f, 1f, 0.025f), new Color(0.25f, 0.25f, 1f, 0.1f), Mathf.PingPong(Time.time * 2f, 2f));
				line.startColor = color;
				line.endColor = new Color(color.r, color.g, color.b, 0f);
			}
		}

		private void FixedUpdate() {
			if (activated) {
				//ModAPI.Draw.Line(startPoint, endPoint);
				var result = Physics2D.LinecastNonAlloc(startPoint, endPoint, buffer, Entrypoint.layerMask);
				for (int i = 0; i < result; i++) {
					var hit = buffer[i];
					if (hit.transform == transform) {
						continue;
					}
					if (!hit.rigidbody) {
						continue;
					}
					if (hit.rigidbody.bodyType != RigidbodyType2D.Dynamic) {
						continue;
					}
					if (!hit.transform.TryGetComponent(out Drone drone)) {
						continue;
					}
					drone.Interfere();
				}
			}
		}
	}
}