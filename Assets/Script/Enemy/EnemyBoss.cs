using System.Collections;
using UnityEngine;

public class EnemyBoss : Enemy
{
    [SerializeField] private EnemySwarm enemySwarmPrefab;
    [SerializeField] private float timeSpawn = 2f; 
    [SerializeField] private float scatterForce = 5f; // Lực bắn quái văng ra xung quanh

    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(SpawnEnemyIE());
    }
    

    IEnumerator SpawnEnemyIE()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeSpawn);
            
            
            GameObject swarmObj = ObjectPoolingManager.instance.GetObject(enemySwarmPrefab.gameObject, transform.position, Quaternion.identity);
            EnemySwarm e = swarmObj.GetComponent<EnemySwarm>();
            
           
            e.originalPrefab = enemySwarmPrefab.gameObject;
            
            
            e.SetUpByMyBoss(this, scatterForce, this.wavePoints, this.portalManager, this.idx);
        }
    }

    protected override void Die()
    {
        base.Die();
        StopAllCoroutines();
    }
}