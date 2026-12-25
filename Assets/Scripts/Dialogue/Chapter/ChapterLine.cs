using UnityEngine;

public readonly struct ChapterLine
{
    public Transform Speaker { get; }
    public string Text { get; }

    // Place the anchor just above the speaker's head.
    public ChapterLine(Transform speaker, string text)
    {
        Speaker = speaker;
        Text = text;
    }
}
