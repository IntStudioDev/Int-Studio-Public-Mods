using UnityEngine;

namespace FloraMod
{
    public static class Mod
    {
        public static void OnLoad()
        {
            Bundle.Load();
            TreeUtils.Setup();

            TreeUtils.Add("Birch", "Birch", "A slender birch with ghostly white bark.");
            TreeUtils.Add("Pine", "Pine", "A sturdy tree with needle-like leaves.");
            TreeUtils.Add("Sakura", "Sakura", "A delicate sakura, scattering pink petals.");
            TreeUtils.Add("SweetCherryTree", "Sweet Cherry Tree", "A sweet cherry tree of the juiciest variety, completely covered with ripe cherries.");
            TreeUtils.Add("SweetCherryTreeBlooming", "Sweet Cherry Tree (Blooming)", "A blooming sweet cherry tree with pinkish-white blossoms.");
            TreeUtils.Add("BerryBush", "Berry Bush", "A bush with red berries, unknown whether they are sour or sweet.");

            ModifyPrefabs();
        }

        public static void Main() => SpawnableUtils.RegisterSpawnables();

        static void ModifyPrefabs()
        {
            var originalMaterial = ModAPI.FindSpawnable("Tall Tree").Prefab.transform.GetChild(0).GetChild(0).GetComponent<Renderer>().sharedMaterial;
            var originalColor = originalMaterial.GetColor("_LeafTint");
            var customMaterial = Bundle.Get<Material>("BaseFoliageMaterial");

            foreach (var spawnable in Resources.FindObjectsOfTypeAll<SpawnableAsset>())
            {
                if (!spawnable.NameToOrderBy.Contains("Foliage"))
                    continue;

                var prefab = spawnable.Prefab;
                foreach (var renderer in spawnable.Prefab.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (renderer.sharedMaterial != originalMaterial)
                        continue;

                    renderer.material = customMaterial;
                    renderer.color = originalColor;

                    renderer.gameObject.AddComponent<FoliageSnow>().Renderer = renderer;
                }
            }
        }
    }
}
