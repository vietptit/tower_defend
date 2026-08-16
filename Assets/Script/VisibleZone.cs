using UnityEngine;

public class VisibleZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {   
       
        if (other.CompareTag("Enemy")) 
        {
            Enemy e = other.GetComponent<Enemy>();    
            if (e != null) 
            {         
                if (e is EnemyStealth enemyStealth)
                {
                    enemyStealth.EnableSmoke(false);
                }
            }
        }
    }
}