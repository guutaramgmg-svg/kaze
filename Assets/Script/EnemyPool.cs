using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    public GameObject enemyPrefab;
    public int poolSize = 10;

    private List<GameObject> pool = new List<GameObject>();

    void Awake()
    {
        Instance = this;

        // 初期生成
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false);  // 非表示
            pool.Add(obj);
        }
    }

    // 敵を取得（必要な時に呼ぶ）
    public GameObject GetEnemy(Vector2 spawnPos)
    {
        foreach (GameObject enemy in pool)
        {
            if (!enemy.activeInHierarchy)
            {
                enemy.transform.position = spawnPos;
                enemy.SetActive(true);

                // HPを初期化
                enemy.GetComponent<EnemyManager>().ResetEnemy();

                return enemy;
            }
        }

        // 足りない時は自動で増やす
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        pool.Add(newEnemy);
        return newEnemy;
    }
}
