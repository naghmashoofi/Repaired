using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Selectable supplies pointer feedback without Button's keyboard submit path.
public sealed class ChapterContinue : Selectable, IPointerClickHandler
{
    private Action advance;
    private PointerEventData press;
    private int openedFrame;

    protected override void OnEnable()
    {
        base.OnEnable();
        // The EventSystem may deliver an already queued press after E opens this UI.
        openedFrame = Application.isPlaying ? Time.frameCount : -1;
    }

    internal void Bind(Action action)
    {
        press = null;
        advance = action;
    }

    public override void OnPointerDown(PointerEventData data)
    {
        base.OnPointerDown(data);
        if (Time.frameCount != openedFrame && IsInteractable() && data.button == PointerEventData.InputButton.Left &&
            data is ExtendedPointerEventData { device: Mouse })
            press = data;
    }

    public void OnPointerClick(PointerEventData data)
    {
        if (press == null || data != press || data.button != PointerEventData.InputButton.Left) return;
        press = null;
        if (IsActive() && IsInteractable()) advance?.Invoke();
    }

    protected override void OnDisable()
    {
        press = null;
        base.OnDisable();
    }
}
