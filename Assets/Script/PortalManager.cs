using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;

public class PortalManager : MonoBehaviour
{
    public int id;
    [SerializeField] WavePoint wavePointPrefab;
    [SerializeField] List<Enemy>enemies= new List<Enemy>();
    
    [SerializeField] List<WavePoint> wavePoints= new List<WavePoint>(); // waypoint nên ở portal



    public Enemy InstanceEnemy(Vector3 pos,Enemy enemy,Transform transformParent)
    {
        if(enemy.gameObject.layer.Equals(LayerMask.NameToLayer("EnemyFly")))
        {
            pos.y+=Random.Range(2f,3f);
            pos.x+=Random.Range(0,2f);
        }

        GameObject _enemy1 = ObjectPoolingManager.instance.GetObject(enemy.gameObject, pos, transform.rotation, transformParent);
        Enemy enemy1 = _enemy1.GetComponent<Enemy>();
        
        // GẮN CHÌA KHÓA CHO QUÁI VẬT NHỚ:
        enemy1.originalPrefab = enemy.gameObject; 
        
        enemies.Add(enemy1);
        enemy1.SetUP(wavePoints, this);
        return enemy1;
    }

    public void RemoveEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);
        Debug.Log("remove enemy");

        if (enemies.Count == 0)
        {
            WaveManager.instance.CheckEndOneRound();
        }
    }

    public int GetRemainingEnemyCount() => enemies.Count; 

    public List<WavePoint> GetListWayPoint()=> wavePoints;

    public void SetListWayPoints(List<WavePointSF> _wavePoints)
    {
        ClearWayPoint();
        foreach(var hit in _wavePoints)
        {
            WavePoint wavePoint= Instantiate(wavePointPrefab,transform);
            
            wavePoint.transform.position=hit.pos;
            wavePoint.transform.localPosition= new Vector3(wavePoint.transform.localPosition.x,1,wavePoint.transform.localPosition.z);
            wavePoints.Add(wavePoint);
        }
        
    }

    public void AddWayPoint_SaveFile()
    {
        ClearWayPoint();
        wavePoints.AddRange(GetComponentsInChildren<WavePoint>());
    }
    void ClearWayPoint()
    {
        // for(int i = wavePoints.Count - 1; i >= 0; i--)
        // {
        //     DestroyImmediate(wavePoints[i].gameObject);

        // }
        // khi nao bug quay lai sau
        wavePoints.Clear();
    }
}
