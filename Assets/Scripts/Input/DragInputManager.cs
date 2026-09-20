using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class DragInputManager : MonoBehaviour
{
    private Patient _heldPatient;
    private Camera _mainCamera;
    private int? _activeTouchId;

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if(InputBlocker.IsBlocking) return;

        // The held patient can die (game over) while input is blocked, and may be pooled or reused by now.
        if(_heldPatient != null && _heldPatient.State != PatientState.Held)
            _heldPatient = null;

        Vector2? pointerCurrentPos = null;
        bool pointerDown = false;
        bool pointerUp = false;

        #if UNITY_EDITOR
        pointerDown = Mouse.current.leftButton.wasPressedThisFrame;
        pointerUp = Mouse.current.leftButton.wasReleasedThisFrame;
        pointerCurrentPos = Mouse.current.position.ReadValue();
        #else
        if(Touchscreen.current != null)
        {
            TouchControl touch = Touchscreen.current.primaryTouch;
            UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();

            if(phase != UnityEngine.InputSystem.TouchPhase.None)
            {
                int touchId = touch.touchId.ReadValue();
                bool isEndPhase = phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled;

                pointerDown = _activeTouchId != touchId;
                pointerUp = isEndPhase && _activeTouchId != null;
                pointerCurrentPos = touch.position.ReadValue();

                _activeTouchId = isEndPhase ? (int?)null : touchId;
            }
            else if(_activeTouchId != null)
            {
                pointerUp = true;
                pointerCurrentPos = touch.position.ReadValue();
                _activeTouchId = null;
            }
        }
        #endif

        if(pointerCurrentPos == null) return;
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(pointerCurrentPos.Value);
        worldPos.z = 0f;

        if(pointerDown && _heldPatient == null)
        {
            TryGrabPatient(worldPos);
        }

        if(pointerUp && _heldPatient != null)
        {
            ReleasePatient(worldPos);
        }
        else if(_heldPatient != null)
        {
            _heldPatient.UpdateDragPosition(worldPos);
        }
    }

    private void TryGrabPatient(Vector3 worldPos)
    {
        Physics2D.SyncTransforms();
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if(hit != null && hit.TryGetComponent(out Patient patient) && patient.State == PatientState.Walking)
        {
            _heldPatient = patient;
            _heldPatient.Freeze();
            HapticsManager.Instance.LightTap();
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

        HapticsManager.Instance.LightTap();

        _heldPatient = null;
    }
}