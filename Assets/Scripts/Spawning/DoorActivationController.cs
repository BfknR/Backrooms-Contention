using UnityEngine;

public class DoorActivationController : MonoBehaviour
{
    [SerializeField] private DoorSpawner secondDoor;
    [SerializeField] private SpawnSeeder spawnSeeder;

    private float elapsedTime;
    private bool activated;

    public void ResetAndStart()
    {
        elapsedTime = 0f;
        activated = false;
        secondDoor.SetActive(false);
        secondDoor.ResetSpawnTimer();
    }

    private void Update()
    {
        if (activated || GameStateManager.Instance.CurrentState != GameState.Playing) return;
        if (spawnSeeder.IsSeeding) return;

        elapsedTime += Time.deltaTime;
        if (elapsedTime >= DifficultyController.Instance.SecondDoorActivationTime)
        {
            activated = true;
            secondDoor.SetActive(true);
            Debug.Log("Second door activated!");
        }
    }
}