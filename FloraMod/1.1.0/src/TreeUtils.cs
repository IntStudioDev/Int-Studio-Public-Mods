using UnityEngine;

namespace FloraMod
{
    static class TreeUtils
    {
        static ParticleSystem _particleSystem;
        static JointBreakSoundBehaviour _jointBreakSound;
        static SoundOnShakeBehaviour _soundOnShake;
        static PhysicalProperties _trunkProperties, _branchProperties;
        static Material _burnableMaterial;

        public static void Setup()
        {
            var treePrefab = ModAPI.FindSpawnable("Tall Tree").Prefab;
            var trunk = treePrefab.transform.Find("Trunk");
            var branch = treePrefab.transform.Find("Branch");

            _particleSystem = trunk.GetComponentInChildren<ParticleSystem>();
            _jointBreakSound = branch.GetComponentInChildren<JointBreakSoundBehaviour>();
            _soundOnShake = trunk.GetComponentInChildren<SoundOnShakeBehaviour>();
            _trunkProperties = trunk.GetComponent<PhysicalBehaviour>().Properties;
            _branchProperties = branch.GetComponent<PhysicalBehaviour>().Properties;
            _burnableMaterial = trunk.GetComponent<SpriteRenderer>().sharedMaterial;
        }

        public static void Add(string prefabName, string displayName, string description)
        {
            var index = 1;
            GameObject prefab;
            var category = ModAPI.FindCategory("Misc.");

            while ((prefab = Bundle.Get<GameObject>($"{prefabName}_{index}")) != null)
            {
                var spawnable = ScriptableObject.CreateInstance<SpawnableAsset>();
                spawnable.name = $"{displayName} {index}";
                spawnable.NameToOrderBy = $"Foliage{prefabName}";
                spawnable.Description = description;
                spawnable.Category = category;
                spawnable.Prefab = prefab;

                var texture = Bundle.Get<Texture2D>($"{prefabName}_{index}_Thumbnail");
                if (texture)
                    spawnable.ViewSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

                ConfigureTree(prefab, prefabName == "Sakura");
                SpawnableUtils.RegisterSpawnable(spawnable);

                index++;
            }
        }

        static void ConfigureTree(GameObject treeObj, bool isSakura)
        {
            treeObj.AddComponent<RandomSpawnedSize>().Range = new Vector2(0.85f, 1.25f);
            treeObj.AddComponent<HingeJointLimitAutofixBehaviour>();
            treeObj.AddComponent<TreeBehaviour>();

            for (var i = 0; i < treeObj.transform.childCount; i++)
            {
                var child = treeObj.transform.GetChild(i);
                if (child.GetComponent<Rigidbody2D>() && !child.GetComponent<PhysicalBehaviour>())
                    ConfigureTreePart(child.gameObject, isSakura);
            }
        }

        static void ConfigureTreePart(GameObject partObj, bool isSakura)
        {
            var phys = partObj.AddComponent<PhysicalBehaviour>();
            phys.Properties = Object.Instantiate(partObj.name == "Trunk" ? _trunkProperties : _branchProperties);

            var spriteRenderer = partObj.GetComponent<SpriteRenderer>();
            spriteRenderer.material = _burnableMaterial;

            partObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            partObj.AddComponent<BurnableSpriteBehaviour>();
            partObj.AddComponent<LocalFirePropagationMap>();
            partObj.AddComponent<FirePropagationFix>().Awake();

            ConfigureFoliage(partObj, isSakura);
            ConfigureJoints(partObj);
        }

        static void ConfigureFoliage(GameObject partObj, bool isSakura)
        {
            for (var j = 0; j < partObj.transform.childCount; j++)
            {
                var foliageObj = partObj.transform.GetChild(j).gameObject;
                foliageObj.AddComponent<Optout>();
                foliageObj.AddComponent<FoliageBehaviour>();

                var renderer = foliageObj.GetComponent<SpriteRenderer>();
                partObj.AddComponent<FoliageSnow>().Renderer = renderer;

                if (j % 4 == 0)
                    AddFoliageEffects(foliageObj, isSakura, renderer.color);
            }
        }

        static void ConfigureJoints(GameObject partObj)
        {
            if (!partObj.TryGetComponent<Joint2D>(out var joint))
                return;

            partObj.AddComponent<BreakJointOnBurnBehaviour>().Joint = joint;
            partObj.AddComponent<BreakJointOnShotBehaviour>().Joint = joint;
            partObj.AddComponent<JointSerialisationHelper>().Joint = joint;

            var jointBreakSound = partObj.AddComponent<JointBreakSoundBehaviour>();
            jointBreakSound.Joints = new[] { joint };
            jointBreakSound.Clips = _jointBreakSound.Clips;
            jointBreakSound.OnBreak = new UnityEngine.Events.UnityEvent();
        }

        static void AddFoliageEffects(GameObject obj, bool isSakura, Color tint)
        {
            var ps = ConfigureParticleSystem(obj, tint);
            obj.AddComponent<EmitParticlesOnShakeBehaviour>();

            var audioSource = obj.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.maxDistance = 100f;

            var soundOnShake = obj.AddComponent<SoundOnShakeBehaviour>();
            soundOnShake.AudioSource = audioSource;
            soundOnShake.Clips = _soundOnShake.Clips;
            soundOnShake.ShakeThreshold = 2f;

            if (isSakura)
                AddExtraSakuraParticles(obj, tint);
        }

        static ParticleSystem ConfigureParticleSystem(GameObject obj, Color tint)
        {
            var ps = obj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.maxParticles = 64;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 5f);
            main.startSize = 0.1142857f;
            main.startSpeed = 0f;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 360f);
            main.gravityModifier = 1f;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBurst(0, new ParticleSystem.Burst
            {
                count = 1,
                cycleCount = 0,
                repeatInterval = 3f,
                probability = 0.03f
            });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.47f;

            var limitVelocity = ps.limitVelocityOverLifetime;
            limitVelocity.enabled = true;
            limitVelocity.drag = new ParticleSystem.MinMaxCurve(64f, 128f);

            var inheritVelocity = ps.inheritVelocity;
            inheritVelocity.enabled = true;
            inheritVelocity.curve = new ParticleSystem.MinMaxCurve(0.5f, 1f);

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(0.1f, 1f),
                new Keyframe(0.79147416f, 1f),
                new Keyframe(1f, 0f, -9.376156f, -9.376156f)
            ));

            var noise = ps.noise;
            noise.enabled = true;
            noise.separateAxes = true;
            noise.strengthX = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(1f, 1f)
            ));
            noise.strengthY = 0f;
            noise.strengthZ = 0f;
            noise.frequency = 0.1f;
            noise.scrollSpeed = 1f;
            noise.quality = ParticleSystemNoiseQuality.Medium;
            noise.positionAmount = 8f;
            noise.rotationAmount = 1080f;

            var collision = ps.collision;
            collision.enabled = true;
            collision.dampen = 1f;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision2D;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            collision.collidesWith = 2048;
            collision.maxCollisionShapes = 256;
            collision.voxelSize = 0.5f;

            var textureSheetAnimation = ps.textureSheetAnimation;
            textureSheetAnimation.enabled = true;
            textureSheetAnimation.mode = ParticleSystemAnimationMode.Sprites;
            textureSheetAnimation.timeMode = ParticleSystemAnimationTimeMode.FPS;
            textureSheetAnimation.fps = 1f;
            textureSheetAnimation.AddSprite(_particleSystem.textureSheetAnimation.GetSprite(0));

            var psRenderer = obj.GetComponent<ParticleSystemRenderer>();
            psRenderer.material = _particleSystem.GetComponent<ParticleSystemRenderer>().sharedMaterial;
            psRenderer.material.SetColor("_LeafTint", tint);

            return ps;
        }

        static void AddExtraSakuraParticles(GameObject parent, Color tint)
        {
            var extraObj = new GameObject("ExtraParticles")
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            extraObj.transform.SetParent(parent.transform, false);

            var extraPS = ConfigureParticleSystem(extraObj, tint);
            var emission = extraPS.emission;
            emission.rateOverTime = 1f;
            emission.SetBurst(0, new ParticleSystem.Burst
            {
                count = 1f,
                cycleCount = 10,
                repeatInterval = 1f,
                probability = 0.01f
            });

            var noise = extraPS.noise;
            noise.rotationAmount = 60f;
        }
    }
}
