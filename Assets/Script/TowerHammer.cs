using System.Collections.Generic;
using UnityEngine;

public class TowerHammer : Tower
{   
    [SerializeField] float timeSlow = 5f;
    
    [Range(0, 1)]
    [SerializeField] float percentSlow = 0.8f; 
    List<Animate_TowerHammer_Wire> animate_TowerHammer_Wires = new List<Animate_TowerHammer_Wire>();
    
    SlowEnemyWithSphereCollider slowEnemyWithSphereCollider;

    protected override void Start()
    {
        base.Start();
       
        animate_TowerHammer_Wires.AddRange(GetComponentsInChildren<Animate_TowerHammer_Wire>());
        slowEnemyWithSphereCollider=GetComponentInChildren<SlowEnemyWithSphereCollider>();
    }

    protected override void AttackEnemy(RaycastHit hit)
    {
        SoundManager.instance.PlaySFXHammerSmashing();
        foreach (var wireAnim in animate_TowerHammer_Wires)
        {
            wireAnim.Anim(timeColldown);
        }
        
        SlowEnemiesWithRange(); 
    }

    void SlowEnemiesWithRange()
    {
        slowEnemyWithSphereCollider.SlowEnemiesWithRange(timeSlow,percentSlow);
        
    }
}