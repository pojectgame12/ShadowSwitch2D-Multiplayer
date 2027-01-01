using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Independent pointer tracking supports movement and jumping at the same time.</summary>
public sealed class TouchControlButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    // Preserve the original serialized enum values in existing scenes.
    public enum Action { Left, Right, RotateLeft, RotateRight, Jump, Lamp, Forward, Backward, Push }
    public Action action;
    private readonly HashSet<int> pointers = new HashSet<int>();
    private Image image;
    private Color normalColor;
    private void Awake()
    {
        image = GetComponent<Image>();
        if (image != null) normalColor = image.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!pointers.Add(eventData.pointerId) || pointers.Count != 1) return;
        SetHeld(true);
        switch (action)
        {
            case Action.Jump: MobileInputState.RequestJump(); break;
            case Action.Lamp: MobileInputState.RequestLamp(); break;
            case Action.Push: MobileInputState.RequestPush(); break;
        }
    }

    public void OnPointerUp(PointerEventData eventData) { Release(eventData.pointerId); }
    public void OnPointerExit(PointerEventData eventData) { Release(eventData.pointerId); }
    private void Release(int pointerId)
    {
        if (pointers.Remove(pointerId) && pointers.Count == 0) SetHeld(false);
    }

    public void ResetPressed()
    {
        pointers.Clear();
        SetHeld(false);
    }

    private void OnDisable() { ResetPressed(); }

    private void SetHeld(bool held)
    {
        switch (action)
        {
            case Action.Left: MobileInputState.left = held; break;
            case Action.Right: MobileInputState.right = held; break;
            case Action.RotateLeft: MobileInputState.rotateLeft = held; break;
            case Action.RotateRight: MobileInputState.rotateRight = held; break;
            case Action.Forward: MobileInputState.forward = held; break;
            case Action.Backward: MobileInputState.backward = held; break;
        }
        if (image != null) image.color = held ? Color.Lerp(normalColor, Color.white, .32f) : normalColor;
    }
}
