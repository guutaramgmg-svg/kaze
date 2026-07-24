using UnityEngine;

public class Enemy : MonoBehaviour
{

    public EnemyManager enemyManager;
    /// <summary>
    /// プレイヤーの攻撃に当たった時
    /// </summary>
    /// <param name="collision"></param>
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            enemyManager.TakeDamage(1);
            collision.gameObject.SetActive(false); // 弾はプールへ戻す
        }
    }
}
