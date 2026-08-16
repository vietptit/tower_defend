using System.Collections.Generic;
using UnityEngine;

public class EnemySpider : Enemy
{
    [SerializeField] TowerDontShot towerDontShot;
    [SerializeField] float timeCooldown = 1f;
    float timeSinceLastShot = 0f;
    [SerializeField] float radius = 1f;
    [SerializeField] float yOfffset = 0.5f;

    protected override void Awake()
    {
        base.Awake();
        
    
    }
    override protected void OnEnable()
    {
        base.OnEnable();
        timeSinceLastShot = timeCooldown;
       
    }

    public override void SetUP(List<WavePoint> wp, PortalManager portal)
    {
        base.SetUP(wp, portal);
         transform.position= new Vector3(transform.position.x,transform.position.y+yOfffset,
                                transform.position.z);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        timeSinceLastShot += Time.fixedDeltaTime;
        if(timeSinceLastShot >= timeCooldown)
        {
            FindTower();
            timeSinceLastShot = 0f;
        }
    }

    void FindTower()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Tower"))
            {
                Vector3 direction = (collider.transform.position - transform.position).normalized;
                TowerDontShot tmp=Instantiate(towerDontShot, transform.position, Quaternion.identity);
                tmp.SetUp(direction);
                break; 
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }
    
}
