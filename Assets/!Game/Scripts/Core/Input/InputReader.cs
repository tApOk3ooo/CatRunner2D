using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : IDisposable
{
    private readonly InputAction _pressAction;
    private readonly InputAction _positionAction;
    private readonly InputAction _deltaAction;

    public bool IsPressed { get; private set; }
    public Vector2 PointerScreenPosition => _positionAction.ReadValue<Vector2>();
    public Vector2 PointerDelta => _deltaAction.ReadValue<Vector2>();

    public event Action<Vector2> OnPointerDown;
    public event Action<Vector2> OnPointerUp;

    public InputReader()
    {
        _pressAction = new InputAction("PointerPress", InputActionType.Button, "<Pointer>/press");
        _positionAction = new InputAction("PointerPosition", InputActionType.Value, "<Pointer>/position");
        _deltaAction = new InputAction("PointerDelta", InputActionType.Value, "<Pointer>/delta");

        _pressAction.started += HandlePressStarted;
        _pressAction.canceled += HandlePressCanceled;

        _pressAction.Enable();
        _positionAction.Enable();
        _deltaAction.Enable();
    }

    public Vector3 GetWorldPosition(Camera camera)
    {
        if (camera == null)
        {
            return Vector3.zero;
        }

        Vector2 screenPos = PointerScreenPosition;
        float zDistance = -camera.transform.position.z;
        Vector3 worldPos = camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));
        worldPos.z = 0f;

        return worldPos;
    }

    private void HandlePressStarted(InputAction.CallbackContext ctx)
    {
        IsPressed = true;
        OnPointerDown?.Invoke(PointerScreenPosition);
    }

    private void HandlePressCanceled(InputAction.CallbackContext ctx)
    {
        IsPressed = false;
        OnPointerUp?.Invoke(PointerScreenPosition);
    }

    public void Dispose()
    {
        _pressAction.started -= HandlePressStarted;
        _pressAction.canceled -= HandlePressCanceled;

        _pressAction.Disable();
        _positionAction.Disable();
        _deltaAction.Disable();

        _pressAction.Dispose();
        _positionAction.Dispose();
        _deltaAction.Dispose();
    }
}
