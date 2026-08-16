using UnityEngine;

public class BulletController : MonoBehaviour
{
    private Rigidbody rigid;
    [SerializeField] private float radius = 5f;
    
    [Header("Prefabs References")]
    [SerializeField] private GameObject bulletPrefab; // Prefab của chính viên đạn này để cất vào Pool
    [SerializeField] private GameObject explorePrefab; // Prefab hiệu ứng nổ
    
    private Collider[] enemies = new Collider[50];
    private float damage;

    TrailRenderer trailRenderer;
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
        trailRenderer=GetComponent<TrailRenderer>();
    }

    void OnEnable()
    {
       
    }

    void FixedUpdate()
    {
        CheckYDistance();
    }

    public void SetUP(Vector3 velocity, float damage)
    {
        rigid.linearVelocity = velocity;
         if(trailRenderer!=null)
            trailRenderer.Clear();
        this.damage = damage;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Road")&&other.gameObject.layer != LayerMask.NameToLayer("Ground")) return;

        
        if (explorePrefab != null)
        {
            SoundManager.instance.PlaySFX_BOOM();

            GameObject expObj = ObjectPoolingManager.instance.GetObject(
                explorePrefab, 
                transform.position + Vector3.up * 0.1f, 
                Quaternion.identity
            );

            ParticleSystem ps = expObj.GetComponent<ParticleSystem>();
            if (ps != null) ps.Play();
            EffectAutoDestroy effectAutoDestroy= expObj.GetComponent<EffectAutoDestroy>();
            if (effectAutoDestroy != null)
            {
                effectAutoDestroy.originalPrefab=explorePrefab;
            }
           
        }

        
        int eNum = Physics.OverlapSphereNonAlloc(transform.position, radius, enemies, LayerMask.GetMask("Enemy"));
        if (eNum > 0)
        {
            
            for (int i = 0; i < eNum; i++)
            {
                Collider hit = enemies[i];
                if (hit != null)
                {
                    Enemy e = hit.GetComponent<Enemy>();
                    if (e != null && e.gameObject.activeSelf)
                    {
                        e.TakeDamage(damage);
                    }
                }
            }
        }

        
        DisableGameobjectBullet();
    }

    private void DisableGameobjectBullet()
    {
        if (bulletPrefab != null)
        {
            ObjectPoolingManager.instance.ReleaseGameobject(ObjectPoolingManager.instance.prefabs[9], gameObject);
        }
        else
        {
            
            gameObject.SetActive(false);
        }
    }

    void CheckYDistance()
    {
        if (transform.localPosition.y <= -10f)
        {
            DisableGameobjectBullet();
        }
    }

    
}