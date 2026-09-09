using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class SeedSpawn
{
    public float time;
    public PatientColor color;
    public bool useTopDoor;
}

public class SpawnSeeder : MonoBehaviour
{
    [SerializeField] private DoorSpawner topDoor;
    [SerializeField] private DoorSpawner bottomDoor;
    [SerializeField] private GameConfig gameConfig;
    [SerializeField] private List<SeedSpawn> seedSpawns;

    private float _elapsedTime;
    private int _nextSeedIndex;
    private bool _isSeeding;
    public bool IsSeeding => _isSeeding;

    public void StartSeeding()
    {
        _elapsedTime = 0f;
        _nextSeedIndex = 0;
        _isSeeding = true;
        topDoor.SetActive(false);
        bottomDoor.SetActive(false);
    }

    private void Update()
    {
        if(!_isSeeding || GameStateManager.Instance.CurrentState != GameState.Playing) return;
        _elapsedTime += Time.deltaTime;

        while(_nextSeedIndex < seedSpawns.Count && _elapsedTime >= seedSpawns[_nextSeedIndex].time)
        {
            SpawnSeeded(seedSpawns[_nextSeedIndex]);
            _nextSeedIndex++;
        }

        if(_nextSeedIndex >= seedSpawns.Count)
        {
            _isSeeding = false;
            topDoor.SetActive(true);
        }
    }

    private void SpawnSeeded(SeedSpawn seed)
    {
        DoorSpawner door = seed.useTopDoor ? topDoor : bottomDoor;
        Rect bounds = ScreenBounds.GetCenterZone(gameConfig);
        Vector3 entryTarget = new Vector3(
            Random.Range(bounds.xMin, bounds.xMax),
            Random.Range(bounds.yMin, bounds.yMax),
            0f
        );

        PatientPool.Instance.Get(seed.color, door.transform.position, entryTarget);
    }
}