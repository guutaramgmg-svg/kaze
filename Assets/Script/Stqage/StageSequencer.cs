using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;




[CreateAssetMenu(menuName = "StageSequncer")]
public class StageSequencer : ScriptableObject
{

    [SerializeField] private string filename = "";
    public enum CommandType
    {
        SETSPEED,
        PUTENEMY
    }

    static readonly Dictionary<string, CommandType> commandlist =
        new Dictionary<string, CommandType>() {
            { "SETSPEED",CommandType.SETSPEED },
            { "PUTENEMY",CommandType.PUTENEMY },
        };

    public struct StageData
    {
        public readonly float eventPos;
        public readonly CommandType command;
        public readonly float arg1, arg2;
        public readonly uint arg3;
        public StageData(float _eventpos, string _command, float _x, float _y, uint _type)
        {
            eventPos = _eventpos;
            command = commandlist[_command];
            arg1 = _x;
            arg2 = _y;
            arg3 = _type;
        }
    }
    StageData[] stageDatas;
    private int stagedataidx = 0;
    [SerializeField] EnemyManager[] enemyPrefabs = default;



    public void Load()
    {

        Debug.Log(enemyPrefabs == null ? "enemyPrefabs is NULL" : "enemyPrefabs OK");
        Debug.Log("filename = " + filename);
        var ta = Resources.Load<TextAsset>(filename);
        Debug.Log(ta == null ? "CSV Load FAILED" : "CSV Load OK");



        //名前から番号を引くための逆引き辞書作成
        var revarr = new Dictionary<string, uint>();
        for (uint i = 0; i < enemyPrefabs.Length; ++i)
        {
            revarr.Add(enemyPrefabs[i].name, i);
        }


        var stagecsvdata = new List<StageData>();
        var csvdata = Resources.Load<TextAsset>(filename).text;
        StringReader sr = new StringReader(csvdata);
        while (sr.Peek() != -1)
        {
            var line = sr.ReadLine();
            var cols = line.Split(',');
            if (cols.Length != 5) continue;

            stagecsvdata.Add(
                new StageData(
                    float.Parse(cols[0]),
                    cols[1],
                    float.Parse(cols[2]),
                    float.Parse(cols[3]),
                    revarr.ContainsKey(cols[4]) ? revarr[cols[4]] : 0)
            //CSVの名前データから逆引き辞書を使って番号を引く
            //敵の名前が間違っていたらEnemyPrefabsの0番を使っておく

            );
        }
        stageDatas = stagecsvdata.OrderBy(item => item.eventPos).ToArray();
    }

    public void Reset()
    {
        stagedataidx = 0;
    }

    public void Step(float _stageProgressTime)
    {
        while (stagedataidx < stageDatas.Length && stageDatas[stagedataidx].eventPos <= _stageProgressTime)
        {
            switch (stageDatas[stagedataidx].command)
            {
                case CommandType.SETSPEED:
                    StageCtrl.Instance.stageSpeed = stageDatas[stagedataidx].arg1;
                    break;

                case CommandType.PUTENEMY:
                    var enmtmp = Instantiate(enemyPrefabs[stageDatas[stagedataidx].arg3]);
                    enmtmp.transform.parent = StageCtrl.Instance.enemyPool;
                    enmtmp.transform.localPosition =
                        new Vector2(stageDatas[stagedataidx].arg1, stageDatas[stagedataidx].arg2);
                    break;
            }
            ++stagedataidx;
        }
    }
}
