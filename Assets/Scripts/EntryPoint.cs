using System.Collections;
using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private Player _playerPrefab;
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private EnemyStorage _enemyStorage;
    [SerializeField] private bool _isSpawnEnemiesLimit;
    
    private const float padding = 1f;
    
    private Vector2 _cameraMin;
    private Vector2 _cameraMax;

    private void Start()
    {
        if (Camera.main != null)
        {
            _cameraMin = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
            _cameraMax = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));
        }

        CreatePlayer();
        StartCoroutine(SpawnEnemies());
    }

    private void CreatePlayer()
    {
        var player = Instantiate(_playerPrefab);
        player.OnDeath += () => Time.timeScale = 0;
        player.Init();
    }

    private IEnumerator SpawnEnemies()
    {
        if (_isSpawnEnemiesLimit)
        {
            for (var i = 0; i < _enemyStorage.MaxEnemies; i++)
            {
                yield return new WaitForSeconds(2f);
                CreateEnemy();
            }
        }
        else
        {
            while (true)
            {
                yield return new WaitForSeconds(2f);
                CreateEnemy();
            }
        }
    }
    
    private void CreateEnemy()
    {
        var data = _enemyStorage.GetRandomData();
        var enemy = Instantiate(_enemyPrefab, GetRandomPosition(), Quaternion.identity);
        enemy.Init(data.Health, data.Damage, data.Speed, data.Size, data.Color);
    }

    private Vector2 GetRandomPosition()
    {
        float randomX, randomY;

        var side = Random.Range(0, 4);
        
        switch (side)
        {
            case 0:
                randomX = _cameraMin.x - Random.Range(padding, padding + 5f);
                randomY = Random.Range(_cameraMin.y, _cameraMax.y);
                break;
            case 1:
                randomX = _cameraMax.x + Random.Range(padding, padding + 5f);
                randomY = Random.Range(_cameraMin.y, _cameraMax.y);
                break;
            case 2:
                randomX = Random.Range(_cameraMin.x, _cameraMax.x);
                randomY = _cameraMax.y + Random.Range(padding, padding + 5f);
                break;
            case 3:
                randomX = Random.Range(_cameraMin.x, _cameraMax.x);
                randomY = _cameraMin.y - Random.Range(padding, padding + 5f);
                break;
            default:
                return Vector2.zero;
        }

        return new Vector2(randomX, randomY);
    }
}