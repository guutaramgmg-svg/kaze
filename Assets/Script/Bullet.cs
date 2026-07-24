using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float maxY = 6f; // この高さを超えたら消す（画面外）

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        rb.linearVelocity = Vector2.up * speed;
    }

    void Update()
    {
        if (transform.position.y > maxY)
        {
            gameObject.SetActive(false); // Destroy の代わり
        }
    }
}
