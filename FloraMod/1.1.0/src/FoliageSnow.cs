using UnityEngine;

namespace FloraMod
{
    [SkipSerialisation]
    public class FoliageSnow : MonoBehaviour
    {
        const float ChangeRate = 0.035f;

        public Renderer Renderer;

        Material _material;
        float _progress;

        void Awake() => _material = Renderer.material;

        void FixedUpdate()
        {
            var factor = (MapConfig.Instance.Settings.Ambient_temperature + 30f) / 60f;
            var rate = MapConfig.Instance.Settings.Snow ? ChangeRate * (1.5f - factor) : -ChangeRate * (0.5f + factor);

            _progress += Time.fixedDeltaTime * rate;
            _progress = Mathf.Clamp(_progress, 0f, 1f);

            _material.SetFloat("_SnowProgress", _progress);
        }
    }
}
