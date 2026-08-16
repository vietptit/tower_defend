using UnityEngine;

public class TowerMachine : Tower
{
    VisualShot_TowerMachine visualShot_TowerMachine;

    protected override void Start()
    {
        base.Start();
        visualShot_TowerMachine=GetComponent<VisualShot_TowerMachine>();
    }
    protected override void AttackEnemy(RaycastHit hit)
    {
        base.AttackEnemy(hit);
        visualShot_TowerMachine.Shot(hit.point);
    }
}
