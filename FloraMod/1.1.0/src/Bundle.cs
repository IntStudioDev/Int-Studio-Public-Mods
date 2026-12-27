using System;
using System.IO;
using System.Collections.Generic;

namespace FloraMod
{
    static class Bundle
    {
        static Dictionary<string, Dictionary<Type, UnityEngine.Object>> _assets = new Dictionary<string, Dictionary<Type, UnityEngine.Object>>();

        public static void Load()
        {
            var type = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");
            var bundle = type.InvokeMember("LoadFromFile", System.Reflection.BindingFlags.InvokeMethod, null, null, new object[]
            {
                Path.Combine(ModAPI.Metadata.MetaLocation, "floramodbundle")
            });

            var assetNames = (string[])type.InvokeMember("GetAllAssetNames", System.Reflection.BindingFlags.InvokeMethod, null, bundle, null);
            foreach (var assetName in assetNames)
            {
                var asset = (UnityEngine.Object)type.InvokeMember("LoadAsset", System.Reflection.BindingFlags.InvokeMethod, null, bundle, new object[]
                {
                    assetName,
                    typeof(UnityEngine.Object)
                });

                if (!_assets.ContainsKey(asset.name))
                    _assets[asset.name] = new Dictionary<Type, UnityEngine.Object>();

                _assets[asset.name][asset.GetType()] = asset;
            }
        }

        public static T Get<T>(string name) where T : UnityEngine.Object
        {
            if (_assets.TryGetValue(name, out var objects) && objects.TryGetValue(typeof(T), out var asset))
                return (T)asset;
            return null;
        }
    }
}
