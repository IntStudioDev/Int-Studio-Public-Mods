using System.Collections.Generic;
using UnityEngine;

namespace DroneMod {
	public class Drone : MonoBehaviour, Messages.IUse {
		private const float vertHoverSpeed = 10f;
		private const float horizHoverSpeed = 3f;
		private const float rotationSpeed = 4f;
		private const float vertThreshold = 0.2f;
		private const float horizThreshold = 0.05f;
		private const float moveSideRotation = 30f;
		private const float upMoveSpeed = 6.5f;
		private const float sideMoveSpeed = 4.5f;
		private const float downMoveSpeed = 4.5f;
		private const float propellerRotationSpeed = 30f;
		private const float collisionDamageImpulseThreshold = 1.5f;
		private const float collisionDamageMultiplier = 0.75f;
		private const float interfenceTime = 2f;

		private static Collider2D[] buffer = new Collider2D[16];

		public bool canControl => controlling && !interfered;

		[SkipSerialisation] public PhysicalBehaviour phys;
		[SkipSerialisation] public Transform[] propellers;
		[SkipSerialisation] public AudioSource audioSource;
		[SkipSerialisation] public DamagableMachineryBehaviour machinery;
		public bool activated;
		public bool attached;
		public bool controlling;
		public float health = 1f;

		private float scaleFactor;
		private float scaleFactorSqr;
		private float targetAngle;
		private float propellerFactor;
		private bool interfered;
		private float interferenceTimer;
		private List<Joint2D> joints = new List<Joint2D>();
		private List<PhysicalBehaviour> attachedObjects = new List<PhysicalBehaviour>();
		private List<WireBehaviour> wires = new List<WireBehaviour>();

		public void Use(ActivationPropagation activation) => activated = !activated;

		public void AddWire(WireBehaviour wire) {
			attached = true;
			wires.Add(wire);
		}

		public void Interfere() {
			interfered = true;
			interferenceTimer = interfenceTime;
		}

		private void Awake() => ContinuousActivationBehaviour.Instance.OnContinuousUpdate.AddListener(OnContinuousUpdate);

		private void OnDestroy() => ContinuousActivationBehaviour.Instance.OnContinuousUpdate.RemoveListener(OnContinuousUpdate);

		private void OnContinuousUpdate(float dt) {
			if (controlling && !machinery.Destroyed && attached && InputSystem.Held("droneActivate")) {
				foreach (var obj in attachedObjects) {
					if (obj) {
						var activation = new ActivationPropagation(true, 0, null);
						Utils.Activations.SendContinuous(activation, obj);
						obj.gameObject.BroadcastMessage("UseContinuous", activation, SendMessageOptions.DontRequireReceiver);
					}
				}
			}
		}

		private void Start() {
			phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("control_butt", "Control", "Toggle controlling", () => controlling = !controlling));
			if (attached) {
				Attach();
			}
		}

		private void FixedUpdate() {
			scaleFactor = Mathf.Abs(transform.localScale.x);
			scaleFactorSqr = scaleFactor * scaleFactor;

			if (interfered) {
				interferenceTimer -= Time.fixedDeltaTime;
				if (interferenceTimer <= 0f) {
					interfered = false;
				}
			}

			var targetFactor = 0f;
			if (activated && !machinery.Destroyed) {
				targetFactor = 1f;

				var moveUp = InputSystem.Held("droneMoveUp");
				var moveDown = InputSystem.Held("droneMoveDown");
				var moveLeft = InputSystem.Held("droneMoveLeft");
				var moveRight = InputSystem.Held("droneMoveRight");
				var vertMove = moveUp || moveDown;
				var horizMove = moveLeft || moveRight;

				targetAngle = 0f;

				if (canControl) {
					if (vertMove) {
						var force = moveUp ? transform.up * upMoveSpeed : -transform.up * downMoveSpeed;
						phys.rigidbody.AddForce(force * scaleFactorSqr);
					}
					if (horizMove) {
						var force = moveLeft ? -transform.right * sideMoveSpeed : transform.right * sideMoveSpeed;
						phys.rigidbody.AddForce(force * scaleFactorSqr);
					}

					if (moveLeft && !moveRight) {
						targetAngle = moveSideRotation;
					} else if (moveRight && !moveLeft) {
						targetAngle = -moveSideRotation;
					}

					if (vertMove) {
						targetFactor += moveDown ? 0.1f : 0.25f;
					}
					if (horizMove) {
						targetFactor += 0.25f;
					}
				}

				if ((!canControl || !vertMove) && phys.rigidbody.velocity.y < -vertThreshold) {
					phys.rigidbody.AddForce(transform.up * vertHoverSpeed * scaleFactorSqr);
				}

				if (!canControl || !horizMove) {
					if (phys.rigidbody.velocity.x < -horizThreshold) {
						phys.rigidbody.AddForce(transform.right * horizHoverSpeed * scaleFactorSqr);
					} else if (phys.rigidbody.velocity.x > horizThreshold) {
						phys.rigidbody.AddForce(-transform.right * horizHoverSpeed * scaleFactorSqr);
					}
				}

				if (interfered) {
					var force = -transform.up * downMoveSpeed;
					phys.rigidbody.AddForce(force * scaleFactorSqr);
				}

				float angle = Mathf.LerpAngle(transform.rotation.eulerAngles.z, (canControl && moveDown ? -targetAngle : targetAngle), Time.fixedDeltaTime * rotationSpeed);
				phys.rigidbody.MoveRotation(angle);
			}

			propellerFactor = Mathf.Lerp(propellerFactor, targetFactor, Time.fixedDeltaTime * 15f);

			audioSource.pitch = propellerFactor * Time.timeScale;
			audioSource.volume = propellerFactor;

			for (int i = 0; i < propellers.Length; i++) {
				propellers[i].Rotate(Vector3.up, propellerFactor * 360f * Time.fixedDeltaTime * propellerRotationSpeed);
			}

			if (audioSource.time > audioSource.clip.length - 0.1f) {
				audioSource.time = 0.1f;
			}
		}

		private void Attach() {
			var result = Physics2D.OverlapCircleNonAlloc(transform.TransformPoint(new Vector3(0f, -0.075f)), 0.075f * scaleFactor, buffer, Entrypoint.layerMask);
			for (int i = 0; i < result; i++) {
				var collider = buffer[i];
				if (collider.transform == transform) {
					continue;
				}
				if (!collider.attachedRigidbody) {
					continue;
				}
				if (collider.attachedRigidbody.bodyType != RigidbodyType2D.Dynamic) {
					continue;
				}
				if (!collider.TryGetComponent(out PhysicalBehaviour phys) || attachedObjects.Contains(phys)) {
					continue;
				}
				var joint = gameObject.AddComponent<FixedJoint2D>();
				joint.connectedBody = collider.attachedRigidbody;
				joints.Add(joint);
				attachedObjects.Add(phys);
			}
			attached = attachedObjects.Count > 0;
		}

		private void Drop() {
			foreach (var joint in joints) {
				joint.breakForce = 0f;
			}
			foreach (var wire in wires) {
				wire.untypedJoint.breakForce = 0f;
			}
			attachedObjects.Clear();
			wires.Clear();
		}

		private void RemoveNulls() {
			var objs = new List<PhysicalBehaviour>(attachedObjects);
			foreach (var obj in objs) {
				if (!obj) {
					attachedObjects.Remove(obj);
				}
			}
			attached = attachedObjects.Count > 0;
		}

		private void Update() {
			if (canControl && !machinery.Destroyed) {
				//ModAPI.Draw.Circle(transform.TransformPoint(new Vector3(0f, -0.075f)), 0.075f * scaleFactor);
				if (InputSystem.Down("droneActivate")) {
					foreach (var obj in attachedObjects) {
						if (obj) {
							var activation = new ActivationPropagation(true, 0, obj.gameObject);
							activation.Target = obj.gameObject;
							Utils.Activations.SendOnce(activation, obj);
							obj.gameObject.BroadcastMessage("Use", activation, SendMessageOptions.DontRequireReceiver);
						}
					}
				}
				if (InputSystem.Down("droneAttach")) {
					RemoveNulls();
					if (attached) {
						Drop();
					} else {
						Attach();
					}
				}
			}
		}

		private void OnJointBreak2D(Joint2D joint) {
			if (joints.Contains(joint)) {
				joints.Remove(joint);
				attached = joints.Count > 0;
			}
		}

		private void OnCollisionEnter2D(Collision2D collision) {
			if (!machinery.Indestructible) {
				var impulse = Utils.GetAverageImpulse(collision.contacts, collision.contacts.Length);
				if (impulse / scaleFactorSqr > collisionDamageImpulseThreshold) {
					machinery.Health -= impulse * collisionDamageMultiplier;
					machinery.SendMessage("ActOnDamage");
				}
			}
		}
	}
}