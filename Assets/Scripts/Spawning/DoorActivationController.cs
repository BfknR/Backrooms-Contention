using UnityEngine;

public class DoorActivationController : MonoBehaviour
{
    [SerializeField] private DoorSpawner secondDoor;

    private float elapsedTime;
    private bool activated;

    public void ResetAndStart()
    {
        elapsedTime = 0f;
        activated = false;
        secondDoor.SetActive(false);
    }

    private void Update()
    {
        if (activated || GameStateManager.Instance.CurrentState != GameState.Playing) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime >= DifficultyController.Instance.SecondDoorActivationTime)
        {
            activated = true;
            secondDoor.SetActive(true);
            Debug.Log("Second door activated!");
        }
    }
}