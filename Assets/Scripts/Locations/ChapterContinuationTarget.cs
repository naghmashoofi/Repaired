using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public sealed class ChapterContinuationTarget : MonoBehaviour, IInteractable
{
    [SerializeField] private ChapterContinuation continuation;
    [SerializeField] private int kind;
    public Transform InteractionTransform=>transform;
    public bool IsAvailable=>isActiveAndEnabled && continuation && (kind==0?continuation.CanUseElin:kind==1?continuation.CanUseClockBox:continuation.CanUseFinalBox);
    public string Prompt=>kind==0?"Talk to Elin":kind==1?"Open Elin's box":"Open Lina's box";
    public void Interact(PlayerInteraction player){if(!IsAvailable)return;if(kind==0)continuation.TalkElin();else if(kind==1)continuation.UseClockBox();else continuation.UseFinalBox();}
}