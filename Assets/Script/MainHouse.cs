using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MainHouse : MonoBehaviour
{
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy")||other.gameObject.layer == LayerMask.NameToLayer("EnemyFly"))
        {
            Enemy e=other.GetComponent<Enemy>();
            e.TakeDamage(99999);
            InGameUI.instance.UpdateCurentThreat(1);
            Debug.Log("Enemy đã xâm nhập vào MainHouse!");
        }
    }
}
