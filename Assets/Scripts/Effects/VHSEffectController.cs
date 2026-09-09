using UnityEngine;
using UnityEngine.Rendering;

public class VHSEffectController : MonoBehaviour
{
    [SerializeField] private Volume vhsVolume;

    private void OnEnable()
    {
        GameStateManager.Instance.OnStateChanged += HandleStateChanged;
        HandleStateChanged(GameStateManager.Instance.CurrentState);
    }

    private void OnDisable()
    {
        GameStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    public void ToggleEffect(bool active) => vhsVolume.weight = active ? 1f : 0f;

    private void HandleStateChanged(GameState newState)
    {
        vhsVolume.weight = newState == GameState.MainMenu ? 1f : 0f;
    }
}