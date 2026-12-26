using UnityEngine;
using System.Collections;

namespace VFXSystem
{
    /// <summary>
    /// Manages environmental visual effects including dust motes, fog volumes,
    /// light shafts, and weather systems (rain/snow).
    /// </summary>
    public class EnvironmentalVFX : MonoBehaviour
    {
        [Header("Weather Effect Keys")]
        [SerializeField] private string _rainKey = "Rain";
        [SerializeField] private string _snowKey = "Snow";
        [SerializeField] private string _dustMotesKey = "DustMotes";
        [SerializeField] private string _fogKey = "FogVolume";
        [SerializeField] private string _lightShaftKey = "LightShafts";

        [Header("Settings")]
        [SerializeField] private float _weatherTransitionTime = 1f;
        [SerializeField] private bool _isRainActive = false;
        [SerializeField] private bool _isSnowActive = false;
        [SerializeField] private float _dustMoteIntensity = 1f;

        public void SetWeather(string weatherType, bool active)
        {
            switch (weatherType.ToLower())
            {
                case "rain":
                    _isRainActive = active;
                    if (active)
                    {
                        PlayEffect(_rainKey);
                    }
                    else
                    {
                        // Stop rain effect
                        if (VFXManager.Instance != null && VFXManager.Instance._pools.TryGetValue(_rainKey, out var pool))
                        {
                            // Pause/stop logic
                        }
                    }
                    break;

                case "snow":
                    _isSnowActive = active;
                    if (active)
                    {
                        PlayEffect(_snowKey);
                    }
                    break;

                case "dust":
                    _dustMoteIntensity = active ? 1f : 0f;
                    if (active)
                    {
                        PlayEffect(_dustMotesKey);
                    }
                    break;
            }
        }

        public void ToggleFog(bool active)
        {
            if (active)
            {
                PlayEffect(_fogKey);
            }
            else
            {
                // Stop fog effect
            }
        }

        public void SetLightShafts(bool active)
        {
            if (active)
            {
                PlayEffect(_lightShaftKey);
            }
        }

        private void PlayEffect(string key)
        {
            if (VFXManager.Instance != null)
            {
                VFXManager.Instance.PlayEffect(key, Vector3.zero, Quaternion.identity, transform);
            }
        }
    }
}