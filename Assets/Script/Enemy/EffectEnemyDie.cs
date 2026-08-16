using UnityEngine;

public class EffectEnemyDie : MonoBehaviour
{
    ParticleSystem ptcle;
    void Awake()
    {
        ptcle=GetComponentInChildren<ParticleSystem>();
        
    }

    void OnEnable()
    {
       
        Invoke(nameof(ReturnToPool), 1f);
    }

    void ReturnToPool()
    {
       
        ObjectPoolingManager.instance.ReleaseGameobject(ObjectPoolingManager.instance.prefabs[0], gameObject);
    }

    void OnDisable()
    {
       
        CancelInvoke(); 
    }

    public void Play() => ptcle.Play();
    
}
