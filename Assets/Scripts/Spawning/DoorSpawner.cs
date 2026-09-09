using UnityEngine;

public enum DoorPosition { Top, Bottom }

public class DoorSpawner : MonoBehaviour
{
    [SerializeField] private DoorPosition doorPosition;
    [SerializeField] private GameConfig gameConfig;

    private float _timeSinceLastSpawn;

    private bool _isActive;
    public void SetActive(bool active) => _isActive = active;
    public void ResetSpawnTimer() => _timeSinceLastSpawn = 0f;

    private void Update()
    {
        if(!_isActive || GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        _timeSinceLastSpawn += Time.deltaTime;

        float interval = DifficultyController.Instance.GetCurrentSpawnInterval();
        if(_timeSinceLastSpawn >= interval)
        {
            _timeSinceLastSpawn = 0f;
            SpawnPatient();
        }
    }

    private void SpawnPatient()
    {
        PatientColor color = Random.value < 0.5f ? PatientColor.Red : PatientColor.Blue;
        Rect bounds = ScreenBounds.GetCenterZone(gameConfig);
        Vector3 entryTarget = new Vector3(
            Random.Range(bounds.xMin, bounds.xMax),
            Random.Range(bounds.yMin, bounds.yMax),
            0f
        );

        PatientPool.Instance.Get(color, transform.position, entryTarget);
    }
}