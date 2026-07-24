using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public int maxHp = 3;
    private int hp;

    /// <summary>
    /// オブジェクトアクティブ
    /// </summary>
    void OnEnable()
    {
        ResetEnemy();
    }

    /// <summary>
    /// エネミーの初期化
    /// </summary>
    public void ResetEnemy()
    {
        hp = maxHp;
    }


    /// <summary>
    /// エネミーがダメージを受けた時
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// エネミーが死んだ時
    /// </summary>
    void Die()
    {
        gameObject.SetActive(false); // 敵を破壊せず非アクティブ化
    }
}
