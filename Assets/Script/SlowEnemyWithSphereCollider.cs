using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowEnemyWithSphereCollider : MonoBehaviour
{
    
    Collider mycolider;
    float timeSlow;
    float percentSlow;

    void Awake()
    {
        mycolider=GetComponent<Collider>();
    }
    public void SlowEnemiesWithRange(float timeSlow,float percentSlow)
    {
        this.timeSlow=timeSlow;
        this.percentSlow=percentSlow;
        TurnOntriggerIn1s();
        
    }

    void TurnOntriggerIn1s()
    {
        StartCoroutine(TurnOnTriggerIE());

    }

    IEnumerator TurnOnTriggerIE()
    {
        mycolider.enabled=true;
        yield return new WaitForSeconds(1f);
        mycolider.enabled=false;
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
    
            other.GetComponent<Enemy>().SetSlowed(timeSlow,percentSlow);
            Debug.Log("Set Slow");
        }

    }


}
