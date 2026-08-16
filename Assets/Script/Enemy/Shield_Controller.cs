using UnityEngine;

public class Shield_Controller : MonoBehaviour
{
    public float shieldHP=50f;

    public void ShieldTakeDame(float damage)
    {
        shieldHP-=damage;
        if (shieldHP <= 0)
        {
            Destroy(gameObject);
        }
    }
}
