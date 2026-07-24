using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageCtrl : MonoBehaviour
{
    [SerializeField] public ObjectPool playerBulletPool = default;
    [SerializeField] public ObjectPool enemyBulletPool = default;
    [SerializeField] public Transform enemyPool = default;
    [SerializeField] public ObjectPool explosionPool = default;

    [SerializeField] private StageSequencer sequencer = default;

//    [SerializeField] public PlayerCtrl playerObj = default;
    public float stageSpeed = 1;
    float stageProgressTime = 0;

    private static StageCtrl instance;
    public static StageCtrl Instance { get => instance; }

    private void Awake()
    {
        instance = this.GetComponent<StageCtrl>();
    }

    // Start is called before the first frame update
    void Start()
    {
        sequencer.Load();
        sequencer.Reset();
        stageProgressTime = 0;

    }

    // Update is called once per frame
    void Update()
    {

        //stage event progress
        sequencer.Step(stageProgressTime);
        stageProgressTime += Time.deltaTime;

        //stage scrolling
        transform.Translate(Vector3.forward * Time.deltaTime * stageSpeed);

        //player control
//        var xaxis = Input.GetAxisRaw("Horizontal");
//        var yaxis = Input.GetAxisRaw("Vertical");
//        playerObj.Move(new Vector3(xaxis, 0, yaxis));


        if (Input.GetButton("Fire1"))
        {
  //          playerObj.Shot();
        }
    }
}
