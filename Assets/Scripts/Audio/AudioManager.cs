using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Stores audio clips with per-clip settings. Right-click the component header (or use the
/// "..." menu) and choose "Spawn Missing Audio Sources" to create an AudioSource child for
/// every clip that doesn't have one yet.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Serializable]
    public class Sound
    {
        [Tooltip("Name used to play this sound from code. Defaults to the clip name if left empty.")]
        public string id;
        public AudioClip clip;
        public AudioMixerGroup mixerGroup;

        [Header("Main Settings")]
        public bool mute;
        public bool playOnAwake;
        public bool loop;
        [Range(0, 256)] public int priority = 128;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(-3f, 3f)] public float pitch = 1f;
        [Range(-1f, 1f)] public float stereoPan = 0f;
        [Range(0f, 1f)] public float spatialBlend = 0f; // 0 = 2D, 1 = 3D

        [Header("Spawned Source (auto-filled)")]
        public AudioSource source;

        public string Key => string.IsNullOrWhiteSpace(id) ? (clip != null ? clip.name : "") : id;

        public void ApplyTo(AudioSource s, float master = 1f)
        {
            if (s == null) return;
            s.clip = clip;
            s.outputAudioMixerGroup = mixerGroup;
            s.mute = mute;
            s.playOnAwake = playOnAwake;
            s.loop = loop;
            s.priority = priority;
            s.volume = volume * master;
            s.pitch = pitch;
            s.panStereo = stereoPan;
            s.spatialBlend = spatialBlend;
        }
    }

    public static AudioManager Instance { get; private set; }
    [Range(0f, 1f)] public float masterVolume = 1f;
    public List<Sound> sounds = new List<Sound>();

    private Dictionary<string, Sound> lookup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        BuildLookup();
    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, Sound>();
        foreach (var s in sounds)
        {
            if (!string.IsNullOrEmpty(s.Key))
                lookup[s.Key] = s;
        }
    }

    // ---------------- Runtime API ----------------

    public void Play(string id)
    {
        if (TryGet(id, out var s) && s.source != null)
            s.source.Play();
    }

    public void PlayOneShot(string id)
    {
        if (TryGet(id, out var s) && s.source != null)
            s.source.PlayOneShot(s.clip, s.volume);
    }

    public void Stop(string id)
    {
        if (TryGet(id, out var s) && s.source != null)
            s.source.Stop();
    }

    public void StopAll()
    {
        foreach (var s in sounds)
            if (s.source != null) s.source.Stop();
    }

    private bool TryGet(string id, out Sound sound)
    {
        if (lookup == null) BuildLookup();
        if (lookup.TryGetValue(id, out sound)) return true;
        Debug.LogWarning($"[AudioManager] No sound found with id '{id}'.", this);
        return false;
    }

    // ---------------- Context Menu ----------------

    [ContextMenu("Spawn Missing Audio Sources")]
    private void SpawnMissingAudioSources()
    {
        int spawned = 0;

        foreach (var sound in sounds)
        {
            if (sound.clip == null) continue;
            if (sound.source != null) continue; // already has one

            var go = new GameObject($"Audio_{sound.Key}");
            go.transform.SetParent(transform, false);

            var src = go.AddComponent<AudioSource>();
            sound.ApplyTo(src, masterVolume);
            sound.source = src;
            spawned++;

#if UNITY_EDITOR
            if (!Application.isPlaying)
                Undo.RegisterCreatedObjectUndo(go, "Spawn Audio Source");
#endif
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
            EditorUtility.SetDirty(this);
#endif
        Debug.Log($"[AudioManager] Spawned {spawned} new AudioSource(s).", this);
    }

    [ContextMenu("Apply Settings To All Sources")]
    private void ApplySettingsToAll()
    {
        foreach (var sound in sounds)
            sound.ApplyTo(sound.source, masterVolume);
    }

    [ContextMenu("Remove All Spawned Audio Sources")]
    private void RemoveAllSpawnedSources()
    {
        foreach (var sound in sounds)
        {
            if (sound.source == null) continue;
            var go = sound.source.gameObject;
            sound.source = null;

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Undo.DestroyObjectImmediate(go);
                continue;
            }
#endif
            Destroy(go);
        }

#if UNITY_EDITOR
        if (!Application.isPlaying)
            EditorUtility.SetDirty(this);
#endif
    }

    // Keeps already-spawned sources in sync when you tweak values in the inspector.
    private void OnValidate()
    {
        foreach (var sound in sounds)
            sound.ApplyTo(sound.source);
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        foreach (var sound in sounds)
            sound.ApplyTo(sound.source, masterVolume);
    }
}