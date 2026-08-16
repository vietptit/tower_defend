using UnityEngine;

public class TowerSpider : Tower
{
    SpiderNetController spiderNetController;
   

    protected override void Start()
    {
        base.Start();
        spiderNetController=GetComponentInChildren<SpiderNetController>();
        
    }

    protected override void FixedUpdate()
    {
        
        if (CanAttackEnemy())
        {
            spiderNetController.ReleasingSpiders();
        }
    }
   
}
