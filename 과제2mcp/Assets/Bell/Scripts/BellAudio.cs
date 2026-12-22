using System.Collections.Generic;
using UnityEngine;

namespace FallenBell
{
    [DisallowMultipleComponent]
    public sealed class BellAudio : MonoBehaviour
    {
        private const string Folder = "Bell/Audio/";
        private const float MusicLevel = 0.54f;
        private const float CrossfadeSeconds = 1.35f;

        private readonly Dictionary<string, AudioSource> songs = new();
        private readonly Dictionary<string, AudioClip> effects = new();
        private readonly AudioSource[] voices = new AudioSource[5];
        private AudioSource current;
        private int variant;

        private void Awake()
        {
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = NewSource();
                voices[i].pitch = 1f + (i - 2) * 0.026f;
            }
        }

        private AudioSource NewSource()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        public void Music(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                current = null;
                return;
            }

            if (!songs.TryGetValue(key, out AudioSource source))
            {
                AudioClip clip = Resources.Load<AudioClip>(Folder + key);
                if (clip == null)
                {
                    Debug.LogWarning($"Music clip not found: {key}", this);
                    return;
                }

                source = NewSource();
                source.clip = clip;
                source.loop = true;
                source.volume = 0f;
                source.priority = 32;
                songs.Add(key, source);
            }

            current = source;
            if (!source.isPlaying)
            {
                source.Play();
            }
        }

        private void Update()
        {
            // Fade from the current gain even if a second transition interrupts the first.
            float delta = Time.unscaledDeltaTime / CrossfadeSeconds;
            foreach (AudioSource source in songs.Values)
            {
                float target = source == current ? MusicLevel : 0f;
                if (source.volume == target)
                {
                    continue;
                }

                source.volume = Mathf.MoveTowards(source.volume, target, delta * MusicLevel);
                if (source.volume == 0f)
                {
                    source.Stop();
                }
            }
        }

        public void Play(string key, float gain = 1f)
        {
            if (string.IsNullOrEmpty(key) || gain <= 0f)
            {
                return;
            }

            if (!effects.TryGetValue(key, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>(Folder + key);
                effects.Add(key, clip);
                if (clip == null)
                {
                    Debug.LogWarning($"Effect clip not found: {key}", this);
                }
            }

            if (clip == null)
            {
                return;
            }

            int voice = 2;
            switch (key)
            {
                case "step":
                case "swing":
                case "swing2":
                case "land":
                case "hit":
                case "rock":
                    variant = (variant + 3) % voices.Length;
                    voice = variant;
                    break;
            }

            voices[voice].PlayOneShot(clip, Mathf.Clamp01(gain) * 0.78f);
        }
    }
}
