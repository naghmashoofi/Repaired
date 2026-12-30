using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class ChapterOpeningTarget : MonoBehaviour, IInteractable
{
    [SerializeField] private ChapterOpening opening;
    [SerializeField] private bool bird;
    [SerializeField] private ChapterContinuation continuation;
    public Transform InteractionTransform => transform;
    public bool IsAvailable => isActiveAndEnabled && opening && (continuation && (bird ? continuation.OwnsBird : continuation.OwnsMara) ? (bird ? continuation.CanUseBird : continuation.CanUseMara) : (bird ? opening.CanInspect : opening.CanTalk));
    public string Prompt => bird ? "Inspect the mechanical bird" : "Talk to Mara";
    public void Interact(PlayerInteraction player)
    {
        if (!IsAvailable) return;
        if(continuation && (bird ? continuation.OwnsBird : continuation.OwnsMara)) { if(bird)continuation.UseBird();else continuation.TalkMara(); }
        else if (bird) opening.Inspect(); else opening.Talk();
    }
}