using System;
using System.Collections.Generic;
using UnityEngine;

namespace FloraMod
{
    public static class SpawnableUtils
    {
        static List<SpawnableAsset> _spawnables = new List<SpawnableAsset>();

        public static void RegisterSpawnable(SpawnableAsset spawnable) => _spawnables.Add(spawnable ?? throw new ArgumentNullException(nameof(spawnable)));

        public static void RegisterSpawnables()
        {
            var catalogBehaviourType = typeof(CatalogBehaviour);
            var spawnableSetField = getField("spawnableSet");
            var spawnableByNameField = getField("spawnableByName");
            var spawnableByPriorNameField = getField("spawnableByPriorName");
            var spawnableByModField = getField("spawnableByMod");

            var spawnableSet = (HashSet<SpawnableAsset>)spawnableSetField.GetValue(CatalogBehaviour.Main);
            var spawnableByName = (Dictionary<string, SpawnableAsset>)spawnableByNameField.GetValue(CatalogBehaviour.Main);
            var spawnableByPriorName = (Dictionary<string, SpawnableAsset>)spawnableByPriorNameField.GetValue(CatalogBehaviour.Main);
            var spawnableByMod = (Dictionary<SpawnableAsset, ModMetaData>)spawnableByModField.GetValue(CatalogBehaviour.Main);

            var registeredSpawnables = new List<SpawnableAsset>();

            foreach (var spawnable in _spawnables)
            {
                if (spawnableByName.ContainsKey(spawnable.name))
                {
                    Debug.LogError($"Spawnable name conflict! There is already a spawnable with the name \"{spawnable.name}\"");
                    continue;
                }

                if (spawnable.HasPriorName)
                {
                    if (string.IsNullOrWhiteSpace(spawnable.PriorName))
                    {
                        Debug.LogError($"{spawnable.PriorName} has no prior name, but it indicates that it should have one");
                        continue;
                    }

                    if (spawnableByPriorName.ContainsKey(spawnable.PriorName))
                    {
                        Debug.LogError($"Spawnable prior name conflict! There is already a spawnable with the prior name \"{spawnable.PriorName}\"");
                        continue;
                    }

                    spawnableByPriorName.Add(spawnable.PriorName, spawnable);
                }

                spawnableByName.Add(spawnable.name, spawnable);
                spawnableSet.Add(spawnable);
                registeredSpawnables.Add(spawnable);
            }

            var metadata = ModAPI.Metadata;
            BackgroundItemLoader.Instance.StartCoroutine(Utils.NextFrameCoroutine(() =>
            {
                foreach (var spawnable in registeredSpawnables)
                    spawnableByMod.Add(spawnable, metadata);
            }));

            System.Reflection.FieldInfo getField(string name) => catalogBehaviourType.GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        }
    }
}
