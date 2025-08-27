using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStorage", menuName = "Data/Enemy", order = 1)]
public class EnemyStorage :ScriptableObject
{
    [SerializeField] private EnemyData[] enemies;
    [SerializeField] private int maxEnemies;
    public int MaxEnemies => maxEnemies;

    public EnemyData GetRandomData()
    {
        var rnd = Random.Range(0, enemies.Length);
        return enemies[rnd];
    }
}
