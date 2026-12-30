using System;

// Original deterministic project effects. No third-party samples or musical source.
public static class ChapterAudioSynthesis
{
    public static readonly string[] CueIds = {
        "Footstep", "DoorEnter", "DoorExit", "Interact", "Button", "Continue", "SpeechPulse",
        "PanelOpen", "PanelClose", "ScrewTurn", "PlateLift", "Wind", "Inspection", "DragStart",
        "Snap", "Return", "GearTest", "Pickup", "MaraReturns", "Install", "WingTest", "DigitChange",
        "BoxUnlock", "Rotate", "WireAttach", "CircuitTest", "SymbolTurn", "Latch", "FinalSnap",
        "SuccessJingle", "RetryJingle"
    };

    public static float[] Build(string cue, int sampleRate = 44100)
    {
        if (sampleRate < 8000 || sampleRate > 192000) throw new ArgumentOutOfRangeException(nameof(sampleRate));
        int id = Array.IndexOf(CueIds, cue);
        if (id < 0) throw new ArgumentException("Unknown project audio cue", nameof(cue));
        bool success = cue == "SuccessJingle", retry = cue == "RetryJingle";
        double seconds = success ? .54 : retry ? .36 : cue == "SpeechPulse" ? .06 : cue == "Wind" || cue == "WingTest" ? .42 : cue == "Footstep" ? .09 : .13;
        var samples = new float[(int)(seconds * sampleRate)];
        uint noise = (uint)(id + 1) * 747796405u;
        for (int i = 0; i < samples.Length; i++)
        {
            double t = (double)i / sampleRate, local = t;
            double frequency = 240 + id * 19;
            if (success) { int note = Math.Min(2, (int)(t / .18)); frequency = note == 0 ? 523.25 : note == 1 ? 659.25 : 783.99; local = t - note * .18; }
            else if (retry) { int note = Math.Min(1, (int)(t / .18)); frequency = note == 0 ? 392 : 349.23; local = t - note * .18; }
            else if (cue == "Footstep") frequency = 105;
            else if (cue == "SpeechPulse") frequency = 330;
            double length = success || retry ? .18 : seconds;
            double attack = Math.Min(1, local / .006), release = Math.Min(1, (length - local) / .025);
            double envelope = Math.Max(0, attack * release) * Math.Exp(-local * (success || retry ? 8 : 15));
            double phase = 2 * Math.PI * (frequency * t + (cue == "Wind" ? 100 * t * t : 0));
            double tone = Math.Sin(phase) * .8 + Math.Sin(phase * 2) * .2;
            noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
            double grit = ((noise & 65535) / 32767.5 - 1) * (cue == "Footstep" || cue == "ScrewTurn" ? .45 : .04);
            samples[i] = (float)((tone + grit) * envelope * .22);
        }
        samples[0] = samples[samples.Length - 1] = 0;
        return samples;
    }
}