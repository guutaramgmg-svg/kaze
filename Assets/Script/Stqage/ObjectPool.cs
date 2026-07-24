using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] PoolContent content = default;
    Queue<PoolContent> objQueue;
    [SerializeField] int MaxObjs = 20;

    // Start is called before the first frame update
    void Start()
    {
        objQueue = new Queue<PoolContent>(MaxObjs);
        for (int i = 0; i < MaxObjs; ++i)
        {
            var tmpobj = Instantiate(content);
            tmpobj.transform.parent = transform;
            tmpobj.transform.localPosition = new Vector3(100, 0, 100);  //“K“–‚É‰æ–ÊŠO
            objQueue.Enqueue(tmpobj);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public PoolContent Launch(Vector3 _position, float _angle)
    {
        if (objQueue.Count <= 0) return null;
        var tmpobj = objQueue.Dequeue();
        tmpobj.gameObject.SetActive(true);
        tmpobj.ShowInStage(_position, _angle); ;

        return tmpobj;
    }

    public void Collect(PoolContent _obj)
    {
        _obj.gameObject.SetActive(false);
        objQueue.Enqueue(_obj);
    }

    public void ResetAll()
    {
        BroadcastMessage("HideFromStage", SendMessageOptions.DontRequireReceiver);
    }
}
