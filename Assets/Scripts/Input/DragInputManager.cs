using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class DragInputManager : MonoBehaviour
{
    private Patient _heldPatient;

    private void Update()
    {
        if(InputBlocker.IsBlocking) return;

        Vector2? pointerCurrentPos = null;
        bool pointerDown = false;
        bool pointerUp = false;

        #if UNITY_EDITOR
        pointerDown = Mouse.current.leftButton.wasPressedThisFrame;
        pointerUp = Mouse.current.leftButton.wasReleasedThisFrame;
        pointerCurrentPos = Mouse.current.position.ReadValue();
        #else
        if(Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            TouchControl touch = Touchscreen.current.touches[0];
            UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();
            pointerDown = phase == UnityEngine.InputSystem.TouchPhase.Began;
            pointerUp = phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled;
            pointerCurrentPos = touch.position.ReadValue();
        }
        #endif

        if(pointerCurrentPos == null) return;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(pointerCurrentPos.Value);
        worldPos.z = 0f;

        if(pointerDown && _heldPatient == null)
        {
            TryGrabPatient(worldPos);
        }
        else if(_heldPatient != null)
        {
            if (pointerUp)
            {
                ReleasePatient(worldPos);
            }
            else
            {
                _heldPatient.transform.position = worldPos;
            }
        }
    }

    private void TryGrabPatient(Vector3 worldPos)
    {
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if(hit != null && hit.TryGetComponent(out Patient patient))
        {
            _heldPatient = patient;
            _heldPatient.Freeze();
        }
    }

    private void ReleasePatient(Vector3 worldPos)
    {
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if(hit != null && hit.TryGetComponent(out PlatformZone platform))
        {
            platform.TryDock(_heldPatient);
        }
        else
        {
            _heldPatient.Unfreeze();
        }

        _heldPatient = null;
    }
}