using UnityEngine;

public class BulletMoving : MonoBehaviour
{
    public float speed = 10f;
    PoolContent poolcontent;

    void Awake()
    {
        poolcontent = GetComponent<PoolContent>();
    }

    void Update()
    {
        // 2D：弾の向いている方向（Z回転）に進む
        transform.Translate(transform.up * speed * Time.deltaTime, Space.World);

        // 画面外に出たらプールに戻す
        Vector2 pos = transform.position;
        if (Mathf.Abs(pos.x) > 5f || Mathf.Abs(pos.y) > 5f)
        {
            poolcontent.HideFromStage();
        }
    }
}
