using UnityEngine;

// Configure the speaker's head anchor once, independently of conversation order.
[DisallowMultipleComponent]
public sealed class ChapterSpeakerVoice : MonoBehaviour
{
    [SerializeField, Range(0.9f, 1.1f)] private float pitch = 1f;

    internal float Pitch => pitch >= 0.9f && pitch <= 1.1f ? pitch : 1f;
}
