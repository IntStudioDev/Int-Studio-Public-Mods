using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static string ModTag = " [INTDS]";

        public static void Main()
        {
            ModAPI.RegisterCategory("Building", "Things used to build.", ModAPI.LoadSprite("Thumbnails/Category.png"));
            Category Category = ModAPI.FindCategory("Building");
            ModAPI.FindSpawnable("Brick Wall").Category = Category;
            ModAPI.FindSpawnable("Stone Brick Wall").Category = Category;
            ModAPI.FindSpawnable("Cobblestone Wall").Category = Category;
            ModAPI.FindSpawnable("Brick Cube").Category = Category;
            ModAPI.FindSpawnable("Concrete slab").Category = Category;
            ModAPI.FindSpawnable("Crate").Category = Category;
            ModAPI.FindSpawnable("Structural Pillar").Category = Category;
            ModAPI.FindSpawnable("I-Beam").Category = Category;
            ModAPI.FindSpawnable("Small I-Beam").Category = Category;
            ModAPI.FindSpawnable("Metal Pole").Category = Category;
            ModAPI.FindSpawnable("Wooden Pillar").Category = Category;

            ModAPI.FindSpawnable("Brick Wall").NameToOrderBy = "AbrickB";
            ModAPI.FindSpawnable("Stone Brick Wall").NameToOrderBy = "AbrickD";
            ModAPI.FindSpawnable("Cobblestone Wall").NameToOrderBy = "AbrickC";
            ModAPI.FindSpawnable("Brick Cube").NameToOrderBy = "AbrickA";
            ModAPI.FindSpawnable("Structural Pillar").NameToOrderBy = "AmetalA";
            ModAPI.FindSpawnable("I-Beam").NameToOrderBy = "AmetalB";
            ModAPI.FindSpawnable("Small I-Beam").NameToOrderBy = "AmetalC";
            ModAPI.FindSpawnable("Metal Pole").NameToOrderBy = "AmetalD";
            ModAPI.FindSpawnable("Crate").NameToOrderBy = "AwoodA";
            ModAPI.FindSpawnable("Wooden Pillar").NameToOrderBy = "AwoodB";
            ModAPI.FindSpawnable("Concrete slab").NameToOrderBy = "AotherA";


            #region Content
            #region Bajojajo
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Bajojajo Cube" + ModTag,
                DescriptionOverride = "Secret bajojajo cube.",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Bajojajo Cube.png"), 
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroy = "Spark";
                    destructible.MinimumImpactForce = 45;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 1750f;
                    destructible.JointBreakTorque = 1750f;
                    destructible.JointFrequency = 10f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder debris 1.png"),
                            position = new Vector3(-0.185f, 0.116f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 1f,
                            disabledCollision = true,
                            velocityOnBreak = 4f,
                            angularVelocityOnBreak = 15f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder debris 2.png"),
                            position = new Vector3(0.113f, 0.128f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 1f,
                            disabledCollision = true,
                            velocityOnBreak = 4f,
                            angularVelocityOnBreak = 15f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 3",
                            sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder debris 3.png"),
                            position = new Vector3(-0.185f, -0.184f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 1f,
                            disabledCollision = true,
                            velocityOnBreak = 4f,
                            angularVelocityOnBreak = 15f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 4",
                            sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder debris 4.png"),
                            position = new Vector3(0f, -0.157f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 1f,
                            disabledCollision = true,
                            velocityOnBreak = 4f,
                            angularVelocityOnBreak = 15f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 5",
                            sprite = ModAPI.LoadSprite("Sprites/Bajojajo Cube/placeholder debris 5.png"),
                            position = new Vector3(0.185f, -0.129f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 1f,
                            disabledCollision = true,
                            velocityOnBreak = 10f,
                            angularVelocityOnBreak = 15f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/Vine Boom Sound Effect.mp3"),
                    };
                }
            });
            #endregion
            #region Wood (Oak) Pillar 
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Oak Pillar" + ModTag,
                NameToOrderByOverride = "AwoodC",
                DescriptionOverride = "A Oak column that can break into 2 pieces",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Oak Pillar.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Oak Pillar/Oak Pillar.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Wood");
                    PhysicalBehaviour.InitialMass = 5;
                    PhysicalBehaviour.rigidbody.mass = 5;
                    PhysicalBehaviour.TrueInitialMass = 5;

                    destructible.MinimumShotDamage = 175f;
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindPhysicalProperties("Wood").ShotImpact.gameObject;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Oak Pillar/Oak Pillar Debris 1.png"),
                            position = new Vector3(0f, -0.83f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Wood"),
                            mass = 3.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0.1f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Oak Pillar/Oak Pillar Debris 2.png"),
                            position = new Vector3(0f, 0.986f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Wood"),
                            mass = 1.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0.1f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/wood_stress-05 #26484.wav"),
                    };
                    AudioClip WoodStressClip = ModAPI.LoadSound("SFX/wood_stress-06custom #26484.wav");
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        HingeJoint2D connectionJoint = destructible.Debris[1].debrisObject.AddComponent<HingeJoint2D>();
                        connectionJoint.anchor = new Vector2(0f, -0.83f);
                        connectionJoint.breakForce = 1150;
                        connectionJoint.breakTorque = 1150;
                        connectionJoint.limits = new JointAngleLimits2D()
                        {
                            min = 30f,
                            max = -30f
                        };
                        connectionJoint.motor = new JointMotor2D
                        {
                            maxMotorTorque = 75f
                        };
                        connectionJoint.connectedBody = destructible.Debris[0].debrisObject.GetComponent<Rigidbody2D>();
                        ActOnJointBreak ActOnJointBreak = destructible.Debris[1].debrisObject.AddComponent<ActOnJointBreak>();
                        ActOnJointBreak.joint = connectionJoint;
                        ActOnJointBreak.OnBreak = new UnityEvent();
                        ActOnJointBreak.OnBreak.AddListener(() =>
                        {
                            AudioSource audioSource = destructible.Debris[1].debrisObject.AddComponent<AudioSource>();
                            destructible.Debris[1].debrisObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                            audioSource.clip = WoodStressClip;
                            audioSource.dopplerLevel = 0f;
                            audioSource.playOnAwake = false;
                            audioSource.rolloffMode = AudioRolloffMode.Linear;
                            audioSource.minDistance = 1f;
                            audioSource.maxDistance = 30f;
                            audioSource.spatialBlend = 1f;
                            audioSource.PlayOneShot(WoodStressClip, 1f);
                        });
                    });
                }
            });
            #endregion
            #region Birch Pillar 
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Birch Pillar" + ModTag,
                NameToOrderByOverride = "AwoodD",
                DescriptionOverride = "A Birch column that can break into 2 pieces",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Birch Pillar.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Birch Pillar/Birch Pillar.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Wood");
                    PhysicalBehaviour.InitialMass = 4;
                    PhysicalBehaviour.rigidbody.mass = 4;
                    PhysicalBehaviour.TrueInitialMass = 4;

                    destructible.MinimumShotDamage = 175f;
                    destructible.MinimumImpactForce = 80f;
                    destructible.MinimumExplosionFragmentDamage = 3f;
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindPhysicalProperties("Wood").ShotImpact.gameObject;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Birch Pillar/Birch Pillar Debris 1.png"),
                            position = new Vector3(0f, -0.83f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Wood"),
                            mass = 2.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0.1f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Birch Pillar/Birch Pillar Debris 2.png"),
                            position = new Vector3(0f, 0.986f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Wood"),
                            mass = 1.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0.1f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/wood_stress-05 #26484.wav"),
                    };
                    AudioClip WoodStressClip = ModAPI.LoadSound("SFX/wood_stress-06custom #26484.wav");
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        HingeJoint2D connectionJoint = destructible.Debris[1].debrisObject.AddComponent<HingeJoint2D>();
                        connectionJoint.anchor = new Vector2(0f, -0.83f);
                        connectionJoint.breakForce = 950;
                        connectionJoint.breakTorque = 950;
                        connectionJoint.limits = new JointAngleLimits2D()
                        {
                            min = 30f,
                            max = -30f
                        };
                        connectionJoint.motor = new JointMotor2D
                        {
                            maxMotorTorque = 45f
                        };
                        connectionJoint.connectedBody = destructible.Debris[0].debrisObject.GetComponent<Rigidbody2D>();
                        ActOnJointBreak ActOnJointBreak = destructible.Debris[1].debrisObject.AddComponent<ActOnJointBreak>();
                        ActOnJointBreak.joint = connectionJoint;
                        ActOnJointBreak.OnBreak = new UnityEvent();
                        ActOnJointBreak.OnBreak.AddListener(() =>
                        {
                            AudioSource audioSource = destructible.Debris[1].debrisObject.AddComponent<AudioSource>();
                            destructible.Debris[1].debrisObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                            audioSource.clip = WoodStressClip;
                            audioSource.dopplerLevel = 0f;
                            audioSource.playOnAwake = false;
                            audioSource.rolloffMode = AudioRolloffMode.Linear;
                            audioSource.minDistance = 1f;
                            audioSource.maxDistance = 30f;
                            audioSource.spatialBlend = 1f;
                            audioSource.PlayOneShot(WoodStressClip, 1f);
                        });
                    });
                }
            });
            #endregion
            #region Cinder Block 
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Cinder Block" + ModTag,
                NameToOrderByOverride = "AotherB",
                DescriptionOverride = "Beautiful cinder block",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Cinder Block.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Cinder Block/Cinder Block.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Concrete");
                    PhysicalBehaviour.InitialMass = 0.575f;
                    PhysicalBehaviour.rigidbody.mass = 0.575f;
                    PhysicalBehaviour.TrueInitialMass = 0.575f;

                    destructible.MinimumShotDamage = 25f;
                    destructible.MinimumImpactForce = 10f;
                    destructible.MinimumExplosionFragmentDamage = 1f;
                    destructible.ParticlesOnDestroyOverride = new GameObject();
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Block/Cinder Block Debris 1.png"),
                            position = new Vector3(-0.227f, 0f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Block/Cinder Block Debris 2.png"),
                            position = new Vector3(-0.027f, 0f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 3",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Block/Cinder Block Debris 3.png"),
                            position = new Vector3(0.212f, 0f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        }
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/rock_crack-01.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-02.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-03.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-04.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Stone Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(1).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            Destroy(smoke.GetComponent<RandomForceAtStart>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<BoxCollider2D>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Brick Stairs
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Brick Stairs" + ModTag,
                DescriptionOverride = "There's no human ever climbing that stairs xd",
                NameToOrderByOverride = "AbrickE",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Brick Stairs.png"),
                AfterSpawn = (Instance) =>
                {
                    float axis;
                    if (Instance.transform.localScale.x > 0)
                        axis = 1;
                    else
                        axis = -1;
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Brick Stairs.png");
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 35f;
                    PhysicalBehaviour.TrueInitialMass = 35f;
                    PhysicalBehaviour.rigidbody.mass = 35f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 300;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 15;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 500f;
                    destructible.JointBreakTorque = 400f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 1.png"),
                            position = new Vector3(-0.356f,-0.444f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 2.png"),
                            position = new Vector3(0.057f,-0.442f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 3",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 3.png"),
                            position = new Vector3(0.385f,-0.357f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 4",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 4.png"),
                            position = new Vector3(-0.129f, -0.144f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 5",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 5.png"),
                            position = new Vector3(0.17f, 0f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 6",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 6.png"),
                            position = new Vector3(0.429f, 0.1f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = true,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 7",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Stairs/Debris 7.png"),
                            position = new Vector3(0.43f, 0.44f, 0f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            if (i == 0 || i == 2 || i == 4 || i == 5)
                            {
                                GameObject Brick = Instantiate<GameObject>(ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(6).gameObject);
                                Destroy(Brick.GetComponent<DetachFromParentOnStart>());
                                Brick.transform.SetParent(destructible.debrisHolder.transform);
                                if (i == 0)
                                    Brick.transform.localPosition = new Vector3(-0.0649999976f * axis, -0.416999996f);
                                if (i == 2)
                                    Brick.transform.localPosition = new Vector3(0.133000001f * axis, -0.289000005f);
                                if (i == 4)
                                    Brick.transform.localPosition = new Vector3(0.280999988f * axis, -0.163000003f);
                                if (i == 5)
                                    Brick.transform.localPosition = new Vector3(0.386f * axis, 0.1f);
                                Brick.transform.localRotation = Quaternion.identity;
                                Brick.GetComponent<FixedJoint2D>().connectedBody = destructible.Debris[i].debrisObject.GetComponent<Rigidbody2D>();
                            }
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                    foreach (Collider2D coll in Instance.GetComponents<Collider2D>())
                    {
                        Destroy(coll);
                    }
                    Instance.AddComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
                    {
                       new Vector2(0.4659996f, 0.5993165f),
                       new Vector2(0.4711819f, 0.4277486f),
                       new Vector2(0.3001301f, 0.4248418f),
                       new Vector2(0.3017821f, 0.2857629f),
                       new Vector2(0.1590173f, 0.2827178f),
                       new Vector2(0.1580849f, 0.1421822f),
                       new Vector2(0.02114105f, 0.1410618f),
                       new Vector2(0.01762724f, 0.0007945299f),
                       new Vector2(-0.1295352f, -0.002945304f),
                       new Vector2(-0.1294646f, -0.1438093f),
                       new Vector2(-0.2706523f, -0.1444086f),
                       new Vector2(-0.2740974f, -0.2870735f),
                       new Vector2(-0.411912f, -0.2876174f),
                       new Vector2(-0.4128219f, -0.4266896f),
                       new Vector2(-0.5989319f, -0.4293682f),
                       new Vector2(-0.6f, -0.6f),
                       new Vector2(0.6f, -0.6f),
                       new Vector2(0.6f, 0.6f)
                    });
                }
            });
            #endregion
            #region Brick Long Stairs
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Brick Long Stairs" + ModTag,
                DescriptionOverride = "A stairs that a human can walk up.",
                NameToOrderByOverride = "AbrickF",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Brick Long Stairs.png"),
                AfterSpawn = (Instance) =>
                {
                    float axis;
                    if (Instance.transform.localScale.x > 0)
                        axis = 1;
                    else
                        axis = -1;

                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Brick Long Stairs.png");
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 35f;
                    PhysicalBehaviour.TrueInitialMass = 35f;
                    PhysicalBehaviour.rigidbody.mass = 35f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 300;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 15;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 500f;
                    destructible.JointBreakTorque = 400f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 1.png"),
                            position = new Vector3(-0.674421549f,-0.412953615f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 2.png"),
                            position = new Vector3(-0.0994215012f,-0.427953601f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 3",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 3.png"),
                            position = new Vector3(0.381578445f,-0.329953611f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 4",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 4.png"),
                            position = new Vector3(0.800167918f,-0.400953621f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 5",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 5.png"),
                            position = new Vector3(-0.241289139f,-0.189023882f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 6",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 6.png"),
                            position = new Vector3(0.241203785f,-0.0451863632f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = true,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 7",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 7.png"),
                            position = new Vector3(0.499578476f,0.144046381f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 8",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 8.png"),
                            position = new Vector3(0.854791164f,-0.0615741163f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 9",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Long Stairs/Debris 9.png"),
                            position = new Vector3(0.772858381f,0.375400662f,-2.16000009f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            if (i == 1 || i == 2 || i == 8)
                            {
                                GameObject Brick = Instantiate<GameObject>(ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(6).gameObject);
                                Destroy(Brick.GetComponent<DetachFromParentOnStart>());
                                Brick.transform.SetParent(destructible.debrisHolder.transform);
                                if (i == 1)
                                    Brick.transform.localPosition = new Vector3(-0.225094557f * axis, -0.35602003f);
                                if (i == 2)
                                    Brick.transform.localPosition = new Vector3(0.394905329f * axis, -0.18302007f, -2.16000009f);
                                if (i == 8)
                                    Brick.transform.localPosition = new Vector3(0.757905245f * axis, 0.203979895f, -2.16000009f);
                                Brick.transform.localRotation = Quaternion.identity;
                                Brick.GetComponent<FixedJoint2D>().connectedBody = destructible.Debris[i].debrisObject.GetComponent<Rigidbody2D>();
                            }
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                    foreach (Collider2D coll in Instance.GetComponents<Collider2D>())
                    {
                        Destroy(coll);
                    }
                    Instance.AddComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
                    {
                       new Vector2(0.5697887f, 0.3135662f),
                       new Vector2(0.31515f, 0.3123848f),
                       new Vector2(0.3157885f, 0.1680026f),
                       new Vector2(0.06185365f, 0.1680307f),
                       new Vector2(0.06065679f, 0.02990174f),
                       new Vector2(-0.1968129f, 0.02620506f),
                       new Vector2(-0.1978631f, -0.1156399f),
                       new Vector2(-0.4559035f, -0.1181378f),
                       new Vector2(-0.4567993f, -0.2574474f),
                       new Vector2(-0.7159765f, -0.2585406f),
                       new Vector2(-0.7178913f, -0.3994551f),
                       new Vector2(-1.014286f, -0.4001561f),
                       new Vector2(-1.014286f, -0.6f),
                       new Vector2(1.014286f, -0.6f),
                       new Vector2(1.014286f, 0.6f),
                       new Vector2(0.8016434f, 0.6000748f),
                       new Vector2(0.7993734f, 0.4556653f),
                       new Vector2(0.5696554f, 0.4561679f)
                    });
                }
            });
            #endregion
            #region Brick Rectangle
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Brick Rectangle" + ModTag,
                DescriptionOverride = "A shorter version of a brick wall",
                NameToOrderByOverride = "AbrickG",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Brick Rectangle.png"),
                AfterSpawn = (Instance) =>
                {
                    float axis;
                    if (Instance.transform.localScale.x > 0)
                        axis = 1;
                    else
                        axis = -1;
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Rectangle/Brick Rectangle.png");
                    Instance.FixColliders();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 35f;
                    PhysicalBehaviour.TrueInitialMass = 35f;
                    PhysicalBehaviour.rigidbody.mass = 35f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 300;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 15;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 500f;
                    destructible.JointBreakTorque = 400f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Rectangle/Debris 1.png"),
                            position = new Vector3(0.00167322159f,-0.386933565f,0),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Rectangle/Debris 2.png"),
                            position = new Vector3(0.00138139725f,-0.0722478628f,0),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 3",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Rectangle/Debris 3.png"),
                            position = new Vector3(0.00138139725f,0.445311666f,0),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            if (i == 1 || i == 2)
                            {
                                GameObject Brick = Instantiate<GameObject>(ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(6).gameObject);
                                Destroy(Brick.GetComponent<DetachFromParentOnStart>());
                                Brick.transform.SetParent(destructible.debrisHolder.transform);
                                if (i == 1)
                                    Brick.transform.localPosition = new Vector3(-0.013999939f * axis, 0.113000035f,0);
                                if (i == 2)
                                    Brick.transform.localPosition = new Vector3(0.0190000534f * axis, 0.254000068f,0);
                                Brick.transform.localRotation = Quaternion.identity;
                                Brick.GetComponent<FixedJoint2D>().connectedBody = destructible.Debris[i].debrisObject.GetComponent<Rigidbody2D>();
                            }
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Small Brick Wall
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Small Brick Wall" + ModTag,
                DescriptionOverride = "This brick block is a bottom of a window frame (upper part is a Tiny Brick Wall)",
                NameToOrderByOverride = "AbrickH",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Small Brick Wall.png"),
                AfterSpawn = (Instance) =>
                {
                    float axis;
                    if (Instance.transform.localScale.x > 0)
                        axis = 1;
                    else
                        axis = -1;
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Small Brick Wall/Small Brick Wall.png");
                    Instance.FixColliders();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 35f;
                    PhysicalBehaviour.TrueInitialMass = 35f;
                    PhysicalBehaviour.rigidbody.mass = 35f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 300;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 15;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 500f;
                    destructible.JointBreakTorque = 400f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Small Brick Wall/Debris 1.png"),
                            position = new Vector3(0.00349664688f,-0.362848759f,-1.60000002f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Small Brick Wall/Debris 2.png"),
                            position = new Vector3(0.000674247742f,0.117942214f,-1.60000002f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 3",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Small Brick Wall/Debris 3.png"),
                            position = new Vector3(0.000674247742f,0.383981347f,-1.60000002f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            if (i == 0 || i == 1 || i == 2)
                            {
                                GameObject Brick = Instantiate<GameObject>(ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(6).gameObject);
                                Destroy(Brick.GetComponent<DetachFromParentOnStart>());
                                Brick.transform.SetParent(destructible.debrisHolder.transform);
                                if (i == 0)
                                    Brick.transform.localPosition = new Vector3(0.0120000001f * axis,-0.180000007f,-1.60000002f);
                                if (i == 1)
                                    Brick.transform.localPosition = new Vector3(-0.00400000019f * axis,-0.0399999991f,-1.60000002f);
                                if (i == 2)
                                    Brick.transform.localPosition = new Vector3(-0.0270000007f * axis ,0.275999993f,-1.60000002f);
                                Brick.transform.localRotation = Quaternion.identity;
                                Brick.GetComponent<FixedJoint2D>().connectedBody = destructible.Debris[i].debrisObject.GetComponent<Rigidbody2D>();
                            }
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Tiny Brick Wall
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Tiny Brick Wall" + ModTag,
                DescriptionOverride = "This brick block is a upper of a window frame (bottom part is a Small Brick Wall)",
                NameToOrderByOverride = "AbrickI",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Tiny Brick Wall.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Tiny Brick Wall/Tiny Brick Wall.png");
                    Instance.FixColliders();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 15f;
                    PhysicalBehaviour.TrueInitialMass = 15f;
                    PhysicalBehaviour.rigidbody.mass = 15f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 100;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 10;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 300f;
                    destructible.JointBreakTorque = 200f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Tiny Brick Wall/Debris 1.png"),
                            position = new Vector3(-0.101251125f,-0.013125062f,-0.610000014f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 0.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Tiny Brick Wall/Debris 2.png"),
                            position = new Vector3(0.114375591f,0,-0.610000014f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 0.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Brick Floor
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Brick Floor" + ModTag,
                DescriptionOverride = "Part of a brick floor",
                NameToOrderByOverride = "AbrickJ",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Brick Floor.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Floor/Brick Floor.png");
                    Instance.FixColliders();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.InitialMass = 15f;
                    PhysicalBehaviour.TrueInitialMass = 15f;
                    PhysicalBehaviour.rigidbody.mass = 15f;
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    destructible.ParticlesOnDestroyOverride = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(0).gameObject;
                    destructible.MinimumImpactForce = 100;
                    destructible.MinimumShotDamage = 500;
                    destructible.MinimumExplosionFragmentDamage = 10;
                    destructible.OverallChance = 0.4f;
                    destructible.LooseConnection = true;
                    destructible.JointBreakForce = 300f;
                    destructible.JointBreakTorque = 200f;
                    destructible.JointFrequency = 30f;
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Floor/Debris 1.png"),
                            position = new Vector3(-0.202651024f,0.00266647339f,-2.30999994f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 0.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Red Brick/Brick Floor/Debris 2.png"),
                            position = new Vector3(0.19998455f,0.00266647339f,-2.30999994f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 0.5f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/brick_wall_smash-01.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-02.wav"),
                        ModAPI.LoadSound("SFX/brick_wall_smash-03.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(5).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            foreach(Collider2D coll in smoke.GetComponents<Collider2D>())
                            {
                                Destroy(coll);
                            }
                            Destroy(smoke.GetComponent<FixedJoint2D>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<ContextMenuOptionComponent>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);
                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion    
            #region Small Cinder Brick 
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Small Cinder Brick" + ModTag,
                NameToOrderByOverride = "AotherB",
                DescriptionOverride = "A thin version of Cinder Block",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Small Cinder Brick.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Small Cinder Brick/Small Cinder Brick.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Concrete");
                    PhysicalBehaviour.InitialMass = 0.575f;
                    PhysicalBehaviour.rigidbody.mass = 0.575f;
                    PhysicalBehaviour.TrueInitialMass = 0.575f;

                    destructible.MinimumShotDamage = 25f;
                    destructible.MinimumImpactForce = 10f;
                    destructible.MinimumExplosionFragmentDamage = 1f;
                    destructible.ParticlesOnDestroyOverride = new GameObject();
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Small Cinder Brick/Debris 1.png"),
                            position = new Vector3(-0.18784523f,0,0),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Small Cinder Brick/Debris 2.png"),
                            position = new Vector3(0.154301643f,0.0012280941f,0),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/rock_crack-01.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-02.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-03.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-04.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Stone Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(1).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            Destroy(smoke.GetComponent<RandomForceAtStart>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<BoxCollider2D>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Cinder Slab 
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Cinder Slab" + ModTag,
                NameToOrderByOverride = "AotherB",
                DescriptionOverride = "A more fragile version of a concrete slab",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Cinder Slab.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Cinder Slab.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Concrete");
                    PhysicalBehaviour.InitialMass = 0.575f;
                    PhysicalBehaviour.rigidbody.mass = 0.575f;
                    PhysicalBehaviour.TrueInitialMass = 0.575f;

                    destructible.MinimumShotDamage = 25f;
                    destructible.MinimumImpactForce = 10f;
                    destructible.MinimumExplosionFragmentDamage = 1f;
                    destructible.ParticlesOnDestroyOverride = new GameObject();
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Chunk 1",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 1.png"),
                            position = new Vector3(-1.26121664f,-0.000438213348f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 2",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 2.png"),
                            position = new Vector3(-0.842988491f,-0.0035173893f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"), 
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 3",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 3.png"),
                            position = new Vector3(-0.45661974f,0,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 4",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 4.png"),
                            position = new Vector3(-0.0878133774f,-0.0035173893f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 5",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 5.png"),
                            position = new Vector3(0.256783009f,-0.00343823433f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 6",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 6.png"),
                            position = new Vector3(0.628725529f,0,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = true,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 7",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 7.png"),
                            position = new Vector3(0.970783234f,0.00600000005f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        },
                        new DebrisSettings
                        {
                            name = "Chunk 8",
                            sprite = ModAPI.LoadSprite("Sprites/Cinder Slab/Debris 8.png"),
                            position = new Vector3(1.33272171f,0.00333046913f,-0.689999998f),
                            properties = ModAPI.FindPhysicalProperties("Brick"),
                            mass = 2f,
                            disabledCollision = false,
                            velocityOnBreak = 0f,
                            angularVelocityOnBreak = 0f
                        }
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/rock_crack-01.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-02.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-03.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-04.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Stone Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(1).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            Destroy(smoke.GetComponent<RandomForceAtStart>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<BoxCollider2D>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #region Concrete Brick
            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Concrete Brick" + ModTag,
                NameToOrderByOverride = "AotherB",
                DescriptionOverride = "Height of this block is equal to half of a concrete slab",
                CategoryOverride = Category,
                ThumbnailOverride = ModAPI.LoadSprite("Thumbnails/Concrete Brick.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Concrete Brick/Concrete Brick.png");
                    Instance.FixColliders();
                    ModdedDestructible destructible = Instance.GetOrAddComponent<ModdedDestructible>();
                    PhysicalBehaviour PhysicalBehaviour = Instance.GetComponent<PhysicalBehaviour>();
                    PhysicalBehaviour.Properties = ModAPI.FindPhysicalProperties("Concrete");
                    PhysicalBehaviour.InitialMass = 0.575f;
                    PhysicalBehaviour.rigidbody.mass = 0.575f;
                    PhysicalBehaviour.TrueInitialMass = 0.575f;

                    destructible.MinimumShotDamage = 25f;
                    destructible.MinimumImpactForce = 10f;
                    destructible.MinimumExplosionFragmentDamage = 1f;
                    destructible.ParticlesOnDestroyOverride = new GameObject();
                    destructible.Debris = new DebrisSettings[]
                    {
                        new DebrisSettings
                        {
                            name = "Debris 1",
                            sprite = ModAPI.LoadSprite("Sprites/Concrete Brick/Debris 1.png"),
                            position = new Vector3(0,-0.21848774f,-2.52999997f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                        new DebrisSettings
                        {
                            name = "Debris 2",
                            sprite = ModAPI.LoadSprite("Sprites/Concrete Brick/Debris 2.png"),
                            position = new Vector3(0,0.213632584f,-2.52999997f),
                            properties = ModAPI.FindPhysicalProperties("Concrete"),
                            mass = 0.0625f,
                            disabledCollision = true,
                            velocityOnBreak = 0.5f,
                            angularVelocityOnBreak = 2f
                        },
                    };
                    destructible.DestroyClips = new AudioClip[]
                    {
                        ModAPI.LoadSound("SFX/rock_crack-01.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-02.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-03.wav"),
                        ModAPI.LoadSound("SFX/rock_crack-04.wav"),
                    };
                    destructible.OnBreak = new UnityEvent();
                    destructible.OnBreak.AddListener(() =>
                    {
                        for (int i = 0; i < destructible.Debris.Length; i++)
                        {
                            var smokePrefab = ModAPI.FindSpawnable("Stone Brick Wall").Prefab.GetComponent<DestroyableBehaviour>().DebrisPrefab.transform.GetChild(1).gameObject;
                            GameObject smoke = Instantiate(smokePrefab, destructible.Debris[i].debrisObject.transform.position, Quaternion.identity);
                            Destroy(smoke.GetComponent<RandomForceAtStart>());
                            Destroy(smoke.GetComponent<Rigidbody2D>());
                            Destroy(smoke.GetComponent<PhysicalBehaviour>());
                            Destroy(smoke.GetComponent<SpriteRenderer>());
                            Destroy(smoke.GetComponent<BoxCollider2D>());
                            Destroy(smoke.GetComponent<DetachFromParentOnStart>());
                            smoke.transform.SetParent(destructible.Debris[i].debrisObject.transform);

                            //UmAPI.CreateDebrisParticles(Instance.transform, new Color[] { new Color(0.68f, 0.68f, 0.68f, 1f), new Color(0.59f, 0.59f, 0.59f, 1f) }, new Sprite[] { }, false, 7, 15, 0.1f, 3f);
                        }
                    });
                }
            });
            #endregion
            #endregion
        }
    }
}
#region Debris stuff
public struct DebrisSettings
{
    public string name;
    public Sprite sprite;
    public Vector3 position;
    public PhysicalProperties properties;
    public float mass;
    public bool disabledCollision;
    public float velocityOnBreak;
    public float angularVelocityOnBreak;
    public GameObject debrisObject;
}
[SkipSerialisation]
public class ModdedDestructible : MonoBehaviour
{
    public DebrisSettings[] Debris;
    public AudioClip[] DestroyClips;
    public string ParticlesOnDestroy;
    public GameObject ParticlesOnDestroyOverride;

    public float OverallChance = 1f;
    public float ShotBreakChance = 1f;

    public float MinimumExplosionFragmentDamage = 5f;
    public float MinimumShotDamage = 50f;
    public float MinimumImpactForce = 100f;

    public UnityEvent OnBeforeBreak = new UnityEvent();
    public UnityEvent OnBreak = new UnityEvent();

    public bool PlayClipOnDestroy = true;
    public bool SpawnParticlesOnDestroy = true;
    public bool ReactToBullets = true;
    public bool ReactToExplosions = true;
    public bool DebrisNotCollidingWithEachother = true;

    public bool LooseConnection = false;
    public float JointBreakForce = 100f;
    public float JointBreakTorque = 100f;
    public float JointFrequency = 5f;
    public float JointDampingRatio = 0.7f;

    public GameObject debrisHolder;

    private bool broken;
    private static readonly ContactPoint2D[] buffer = new ContactPoint2D[8];

    void Start()
    {
    }

    void Update()
    {
    }

    public void Shot(Shot shot)
    {
        if (!ReactToBullets)
        {
            return;
        }
        if (shot.damage < MinimumShotDamage)
        {
            return;
        }
        if (ShotBreakChance < UnityEngine.Random.value)
        {
            return;
        }
        Break(default(Vector2));
    }
    public void OnFragmentHit(float force)
    {
        if (force < MinimumExplosionFragmentDamage)
        {
            return;
        }
        if (!ReactToExplosions)
        {
            return;
        }
        Break(default(Vector2));
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        EvaluateCollision(collision);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        EvaluateCollision(collision);
    }
    private void EvaluateCollision(Collision2D collision)
    {
        int contacts = collision.GetContacts(ModdedDestructible.buffer);
        if (Utils.GetMinImpulse(ModdedDestructible.buffer, contacts) < MinimumImpactForce)
        {
            return;
        }

        Break(collision.otherRigidbody.velocity - collision.relativeVelocity);
    }
    public void Break(Vector2 velocity = default(Vector2))
    {
        if (broken)
        {
            return;
        }
        if (OverallChance < UnityEngine.Random.value)
        {
            return;
        }
        broken = true;
        Destroy(velocity);
    }
    public void Destroy(Vector2 velocity = default(Vector2))
    {
        GameObject DebrisHolder = new GameObject(gameObject.name + " Debris");
        DebrisHolder.transform.position = transform.position;
        DebrisHolder.transform.rotation = transform.rotation;
        DebrisHolder.AddComponent<DebrisComponent>();
        debrisHolder = DebrisHolder;

        #region On Before Break Event
        UnityEvent onBeforeBreak = OnBeforeBreak;
        if (onBeforeBreak == null)
        {
            onBeforeBreak = new UnityEvent();
        }
        onBeforeBreak.Invoke();
        #endregion
        #region Destroy Audio
        if (PlayClipOnDestroy)
        {
            AudioSource audioSource = DebrisHolder.AddComponent<AudioSource>();
            DebrisHolder.AddComponent<AudioSourceTimeScaleBehaviour>();
            int r = UnityEngine.Random.Range(0, DestroyClips.Length);
            audioSource.clip = DestroyClips[r];
            audioSource.dopplerLevel = 0f;
            audioSource.playOnAwake = false;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 1f;
            audioSource.maxDistance = 30f;
            audioSource.spatialBlend = 1f;
            audioSource.PlayOneShot(DestroyClips[r], 1f);
        }
        #endregion
        #region Destroy Particles
        if (SpawnParticlesOnDestroy)
        {
            if (ParticlesOnDestroyOverride)
            {
                GameObject Particles = Instantiate(ParticlesOnDestroyOverride, transform.position, Quaternion.identity);
            }
            else
            {
                ModAPI.CreateParticleEffect(ParticlesOnDestroy, transform.position);
            }
        }
        #endregion
        #region Spawning Debris
        for (int i = 0; i < Debris.Length; i++)
        {
            var DebrisObject = ModAPI.CreatePhysicalObject("Debris" + Debris[i].name, Debris[i].sprite);
            Transform DebrisTransform = DebrisObject.transform;
            var PhysicalBehaviour = DebrisObject.GetComponent<PhysicalBehaviour>();
            //DebrisObject.AddComponent<DebrisComponent>();

            DebrisTransform.SetParent(DebrisHolder.transform);
            DebrisTransform.localRotation = Quaternion.identity;
            float px = Debris[i].position.x * transform.localScale.x;
            float py = Debris[i].position.y * transform.localScale.y;
            DebrisTransform.localPosition = new Vector3(px, py, 0f);
            DebrisTransform.localScale = transform.localScale;

            float v = UnityEngine.Random.Range(-Debris[i].velocityOnBreak, Debris[i].velocityOnBreak);

            PhysicalBehaviour.rigidbody.velocity = velocity + new Vector2(v, v);
            PhysicalBehaviour.rigidbody.AddTorque(UnityEngine.Random.Range(-1f, 1f) * Debris[i].angularVelocityOnBreak / 3f, ForceMode2D.Impulse);
            PhysicalBehaviour.Properties = Debris[i].properties;
            PhysicalBehaviour.InitialMass = Debris[i].mass;
            PhysicalBehaviour.rigidbody.mass = Debris[i].mass;
            PhysicalBehaviour.TrueInitialMass = Debris[i].mass;
            Debris[i].debrisObject = DebrisObject;
            if (Debris[i].disabledCollision)
            {
                DebrisObject.layer = 10;
            }
            if (LooseConnection && i > 0)
            {
                var joint = DebrisObject.AddComponent<FixedJoint2D>();
                joint.breakForce = JointBreakForce;
                joint.breakTorque = JointBreakTorque;
                joint.frequency = JointFrequency;
                joint.dampingRatio = JointDampingRatio;
                if (DebrisObject != null)
                {
                    if (i > 0)
                    {
                        Rigidbody2D connectedRigidbody = Debris[i - 1].debrisObject.GetComponent<Rigidbody2D>();
                        SpriteRenderer currentSpriteRenderer = DebrisObject.GetComponent<SpriteRenderer>();
                        Vector2 closestPoint = currentSpriteRenderer.bounds.ClosestPoint(connectedRigidbody.transform.position);
                        joint.anchor = DebrisObject.transform.InverseTransformPoint(closestPoint);
                        joint.connectedBody = connectedRigidbody;
                    }
                }
                else
                {
                    Debug.LogError("DebrisObject is null.");
                    Destroy(joint);
                }
            }
        }
        if (DebrisNotCollidingWithEachother)
        {
            NoCollide NoCollide = DebrisHolder.AddComponent<NoCollide>();
            NoCollide.NoCollideSetA = DebrisHolder.GetComponentsInChildren<Collider2D>();
            NoCollide.NoCollideSetB = DebrisHolder.GetComponentsInChildren<Collider2D>();
        }
        #endregion
        #region On Break event and other stuff
        ReplaceUndoEntryWith(transform, DebrisHolder);
        transform.GetComponent<PhysicalBehaviour>().Disintegrate();
        UnityEvent onBreak = OnBreak;
        if (onBreak == null)
        {
            return;
        }
        onBreak.Invoke();
        #endregion
    }
    internal static void ReplaceUndoEntryWith(Transform originalParent, GameObject createdDebris)
    {
        if (UndoControllerBehaviour.FindRelevantAction(originalParent.root.gameObject, out IUndoableAction undoableAction))
        {
            if (undoableAction is ObjectCreationAction objectCreationAction)
            {
                objectCreationAction.RelevantObjects.Add(createdDebris);
            }
            else if (undoableAction is PasteLoadAction pasteLoadAction)
            {
                List<UnityEngine.Object> relevantObjects = (List<UnityEngine.Object>)typeof(PasteLoadAction).GetProperty("RelevantObjects").GetValue(pasteLoadAction);
                relevantObjects.Add(createdDebris);
            }
        }
    }
}
#endregion
// Originally uploaded by 'Int, Um Idk'. Do not reupload without their explicit permission.
