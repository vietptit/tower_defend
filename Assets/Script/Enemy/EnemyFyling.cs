using System.Collections.Generic;
using UnityEngine;

public class EnemyFyling : Enemy
{
   public float yOfffset=2f;
   


    public override void SetUP(List<WavePoint> wp, PortalManager portal)
    {
        base.SetUP(wp, portal);
        transform.position= new Vector3(transform.position.x,transform.position.y+yOfffset,
                                transform.position.z);
        ObjectPoolingManager.instance.GetObject(ObjectPoolingManager.instance.prefabs[1],
                                                                        transform.position,transform.rotation);
    }
}
