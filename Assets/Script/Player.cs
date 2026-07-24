using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Player : MonoBehaviour
{

    #region 回転関連
    public Image indicatorImage;
    public Text chargeText;      // 周回数表示（任意）

    [Header("Tuning")]
    public float minDeltaAngle = 0.5f;
    public float minRadius = 30f;
    public float minFlickDistance = 50f; // フリック認識距離（ピクセル）

    List<Vector2> points = new List<Vector2>();
    bool tracking = false;
    float lastAngle = 0f;
    Vector2 dynamicCenter;
    float accumulatedAngle = 0f;
    int rotationDirection = 0;
    #endregion

    #region フリック関連
    Vector2 touchStartPos; // フリック判定用
    float touchStartTime;          // タッチ開始時間
    public float maxFlickTime = 0.3f; // フリックと認識する最大時間
    #endregion

    #region プレイヤー関連
    #region プレイヤー移動
    [Header("PlayerMove")]
    public Rigidbody2D playerRb;
    int currentColumn = 1;
    float[] columns;
    bool isMoving = false;

    #endregion

    #region　プレイヤー攻撃
    [Header("PlayerAttack")]
    private int lastRoundCount = 0;

    #endregion

    #endregion

    //    public BulletPool bulletPool;

    private ObjectPool bulletPool;
    private float shootInterval = 0;

    public Transform firePoint;

    void Start()
    {
        // 弾プール初期化
        bulletPool = StageCtrl.Instance.playerBulletPool;
        
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 3f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 3f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 3f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 2f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 2f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 2f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 1f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 1f));
    //EnemyPool.Instance.GetEnemy(new Vector2(Random.Range(-2f, 2f), 1f));

    float orthoWidth = Camera.main.orthographicSize * Camera.main.aspect;
            float laneWidth = orthoWidth * 0.6f;

            columns = new float[] { -laneWidth, 0f, laneWidth };
    }

    void Update()
    {
        // 攻撃インターバル
        shootInterval -= Time.deltaTime;

        Vector2 pos;
        bool down = false, move = false, up = false;

        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            pos = t.position;
            down = t.phase == TouchPhase.Began;
            move = t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary;
            up = t.phase == TouchPhase.Ended;
        }
        else
        {
            pos = Input.mousePosition;
            down = Input.GetMouseButtonDown(0);
            move = Input.GetMouseButton(0);
            up = Input.GetMouseButtonUp(0);
        }

        //クリック開始
        if (down)
        {
            tracking = true;
            points.Clear();
            rotationDirection = 0;
            touchStartPos = pos; // フリック開始位置
            touchStartTime = Time.time; // タッチ開始時間を記録
        }
        //クリック中
        if (move && tracking)
        {
            points.Add(pos);
            if (points.Count < 6) return;
            dynamicCenter = CalculateCentroid(points);
            float angle = GetAngle(pos, dynamicCenter);

            if (points.Count == 6)
            {
                //6カウント以上ならフリックではない

                lastAngle = angle;
                return;
            }

            float deltaAngle = Mathf.DeltaAngle(lastAngle, angle);
            lastAngle = angle;

            if (Mathf.Abs(deltaAngle) < minDeltaAngle) return;

            float radius = Vector2.Distance(pos, dynamicCenter);
            if (radius < minRadius) return;

            if (rotationDirection == 0)
                rotationDirection = (deltaAngle > 0) ? 1 : -1;

            if ((deltaAngle > 0 && rotationDirection < 0) ||
                (deltaAngle < 0 && rotationDirection > 0))
                return;

            // 回転方向
            string rotationStr = (rotationDirection > 0) ? "Left Rotation" :
                     (rotationDirection < 0) ? "Right Rotation" : "None";

            Debug.Log("Rotation Direction: " + rotationStr);

            accumulatedAngle += Mathf.Abs(deltaAngle);


            indicatorImage.fillClockwise = (rotationDirection < 0);
            indicatorImage.fillAmount = Mathf.Clamp01((accumulatedAngle % 360f) / 360f);
            int rounds = Mathf.FloorToInt(accumulatedAngle / 360f);

            if (chargeText != null)
            {
                chargeText.text = "x" + rounds.ToString();
            }
            if (rounds > lastRoundCount)
            {
                AttackAction();
                lastRoundCount = rounds;
            }

        }
        //クリック終了
        if (up)
        {
            if (isMoving)
            {
                // 移動が終わるまではフリック無効
                ResetRotationUI();
                return;
            }

            // フリック判定
            float touchDuration = Time.time - touchStartTime; // タッチ時間を計算
            Vector2 diff = pos - touchStartPos;
            //// フリック判定：距離＋時間条件を満たす場合のみ
            if (!isMoving &&
                diff.magnitude >= minFlickDistance && touchDuration <= maxFlickTime)
            {
                if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y) * 0.3f)
                {
                    // 横フリック
                    if (diff.x > 0) MovePlayer(1);
                    else MovePlayer(-1);
                }
                else
                {
                    // 縦フリック
                    PerformAction("C");
                }
            }
            ResetRotationUI();
        }
    }

    void ResetRotationUI()
    {
        lastRoundCount = 0;
        accumulatedAngle = 0f;
        rotationDirection = 0;

        indicatorImage.fillAmount = 0f;
        if (chargeText != null) chargeText.text = "x0";
    }


    void AttackAction()
    {
        Debug.Log("Attack!");
        // ここに攻撃処理を実装
        //GameObject b = bulletPool.GetBullet();
        //b.transform.position = firePoint.position;
        //b.transform.rotation = Quaternion.identity;
        if (shootInterval > 0) return;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + transform.up * 0.2f;

        float angleZ = transform.eulerAngles.z;

        var obj = bulletPool.Launch(spawnPos, angleZ);

        if (obj != null)
        {
            var bullet = obj.GetComponent<BulletMoving>();
            bullet.speed = 10f;
        }

        shootInterval = 0.1f;
    }

    void PerformAction(string actionName)
    {
        Debug.Log("Perform Action: " + actionName);

        switch (actionName)
        {
            case "A": // 右フリック
                MovePlayer(1);
                break;
            case "B": // 左フリック
                MovePlayer(-1);
                break;
            case "C": // 上下フリック
                      // 必要なら上下フリック処理
                break;
        }
    }

    private Vector2 targetPos;
    private float moveSpeed = 10f; // 移動スピード（秒ではなく単位/秒）

    // プレイヤーを左右に移動（1で右、-1で左）
    void MovePlayer(int direction)
    {
        if (playerRb == null) return;

        // 移動中なら何もしない
        if (isMoving) return;

        // 移動開始
        isMoving = true;

        //列インデックス更新
        currentColumn = Mathf.Clamp(currentColumn + direction, 0, 2);
        targetPos = new Vector2(columns[currentColumn], playerRb.position.y);

        // 移動コルーチンを開始
        StopAllCoroutines(); // 他の移動が走っていたら停止
        StartCoroutine(MovePlayerCoroutine(targetPos, 0.2f)); // 0.2秒で移動
    }
    private System.Collections.IEnumerator MovePlayerCoroutine(Vector2 targetPos, float duration)
    {
        Vector2 startPos = playerRb.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // 線形補間
            Vector2 newPos = Vector2.Lerp(startPos, targetPos, t);
            playerRb.MovePosition(newPos);
            yield return null;
        }

        // 最終的に正確にターゲット位置に
        playerRb.MovePosition(targetPos);

        isMoving = false;
    }

    Vector2 CalculateCentroid(List<Vector2> pts)
    {
        float x = 0, y = 0;
        foreach (var p in pts)
        {
            x += p.x;
            y += p.y;
        }
        return new Vector2(x / pts.Count, y / pts.Count);
    }

    float GetAngle(Vector2 pos, Vector2 center)
    {
        return Mathf.Atan2(pos.y - center.y, pos.x - center.x) * Mathf.Rad2Deg;
    }
}
