using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A owns the Chapter calls/bindings. This component never advances story state or owns input locks.
public sealed class ChapterAudioPresentation : MonoBehaviour
{
    [SerializeField] private AudioClip gameplay;
    [SerializeField] private AudioClip maraVerse;
    [SerializeField] private AudioClip linaSong;
    [SerializeField] private AudioClip linaMessage;
    [SerializeField, Range(0, 1)] private float musicVolume = .12f;
    [SerializeField, Range(0, 1)] private float effectsVolume = .5f;
    private AudioSource music, effects, recording;
    private readonly Dictionary<string, AudioClip> cues = new();
    private int sequence;
    public bool HasMaraVerse => maraVerse;
    public bool HasFinalRecording => linaSong && linaMessage;
    public bool IsRecording => recording && recording.isPlaying;

    private AudioSource Source(bool loop, float volume)
    {
        var source = gameObject.AddComponent<AudioSource>(); source.playOnAwake = false;
        source.spatialBlend = 0; source.loop = loop; source.volume = volume; return source;
    }
    private void Awake()
    {
        music = Source(true, musicVolume); effects = Source(false, effectsVolume); recording = Source(false, 1);
    }
    public AudioClip GetCueClip(string cue)
    {
        if (cues.TryGetValue(cue, out var clip)) return clip;
        if (Array.IndexOf(ChapterAudioSynthesis.CueIds, cue) < 0) return null;
        var data = ChapterAudioSynthesis.Build(cue);
        clip = AudioClip.Create("Repaired " + cue + " (project code)", data.Length, 1, 44100, false);
        clip.SetData(data, 0); cues.Add(cue, clip); return clip;
    }
    public bool PlayCue(string cue)
    {
        var clip = GetCueClip(cue); if (!clip || !effects) return false;
        effects.PlayOneShot(clip); return true;
    }
    public bool StartGameplay()
    {
        if (!gameplay || !music) return false;
        if (music.isPlaying && music.clip == gameplay) return true;
        music.clip = gameplay; music.volume = musicVolume; music.Play(); return true;
    }
    public bool PlayMaraVerse(Action completed)
    {
        if (!maraVerse || !recording) return false;
        Begin(new[] {maraVerse}, 0, completed, true); return true;
    }
    public bool PlayFinalRecording(Action completed) => PlayFinalRecording(null, completed);
    public bool PlayFinalRecording(Action messageStarted, Action completed)
    {
        if (!HasFinalRecording || !recording) return false;
        Begin(new[] {linaSong, linaMessage}, 1, completed, false, messageStarted); return true;
    }
    private void Begin(AudioClip[] clips, float gap, Action completed, bool resumeMusic, Action messageStarted = null)
    {
        StopAllCoroutines(); recording.Stop(); int token = ++sequence;
        music.Pause(); effects.Stop(); StartCoroutine(Play(clips, gap, completed, token, resumeMusic, messageStarted));
    }
    private IEnumerator Play(AudioClip[] clips, float gap, Action completed, int token, bool resumeMusic, Action messageStarted)
    {
        for (int i = 0; i < clips.Length; i++)
        {
            if (i == 1) messageStarted?.Invoke();
            recording.clip = clips[i]; recording.Play();
            while (recording.isPlaying && token == sequence) yield return null;
            if (token != sequence) yield break;
            if (i + 1 < clips.Length && gap > 0) yield return new WaitForSecondsRealtime(gap);
        }
        if (token == sequence) { if (resumeMusic) music.UnPause(); completed?.Invoke(); }
    }
    public void StopAllForReplay()
    {
        ++sequence; StopAllCoroutines(); if (music) music.Stop(); if (effects) effects.Stop(); if (recording) recording.Stop();
    }
    private void OnDisable() => StopAllForReplay();
    private void OnDestroy() { foreach (var clip in cues.Values) if (clip) Destroy(clip); cues.Clear(); }
}