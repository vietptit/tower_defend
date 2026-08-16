using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class SpiderBotController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float distance = 1f;
    
    [SerializeField] LayerMask DefaultOrRoad;
    [SerializeField] Enemy target;
    [SerializeField] float radius=2f;
    [SerializeField] float damage=10f;
    ParticleSystem effectExplose;
    Animate_TowerHammer_Wire myBoss;
    NavMeshAgent agent;
    Collider[] collidersEnemy= new Collider[50];
    ObjectPoolingManager objectPoolingManager;
    
    private bool isGrounded = false; 
   
    private float searchTimer = 0f; 

    void Awake()
    {
        
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        objectPoolingManager=ObjectPoolingManager.instance;
    }

    public void SetUp(Animate_TowerHammer_Wire myBos)
    {
        this.myBoss = myBos;
        
        // ---  RESET CHỈ SỐ ---
        isGrounded = false; // Xóa ký ức chạm đất
        target = null;      // Xóa ký ức mục tiêu cũ
        searchTimer = 0f;   // Reset bộ đếm thời gian tìm địch
        
        if (agent != null) 
        {
            agent.enabled = false; // Phải tắt Agent đi để nhện lơ lửng trên búa, chờ Raycast chạm đất mới bật lên
        }
    }

    void Update()
    {
        if (!isGrounded)
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, distance, DefaultOrRoad))
            {
                isGrounded = true; 
                if (myBoss != null) myBoss.SetBoolHaveSpiderBot(false);
                
                transform.position = hit.point;
                agent.enabled = true;
            }
            else
            {
                if (myBoss != null)
                {
                    transform.position = myBoss.GetTransforRefChild().position;
                }
            }
        }
        else 
        {
            // 1. KHI KHÔNG CÓ KẺ ĐỊCH
            if (target == null) 
            {
               
                if (agent.isOnNavMesh && agent.isActiveAndEnabled)
                {
                    agent.isStopped = true;         // Bóp phanh
                    agent.ResetPath();              // Xóa đường đi cũ trong đầu
                    agent.velocity = Vector3.zero;  // Triệt tiêu lực trượt (quán tính)
                }

                searchTimer -= Time.deltaTime;
                if (searchTimer <= 0)
                {
                    FindCrowRangeEnemyBest();
                    searchTimer = 0.5f;
                }
            }
            // 2. KHI ĐÃ TÌM THẤY KẺ ĐỊCH
            else 
            {
                if (target.cntStealth > 0 || !target.gameObject.activeSelf) 
                {
                    target = null;
                }
                else if (agent.isOnNavMesh && agent.isActiveAndEnabled) 
                {
                    // THÊM DÒNG NÀY ĐỂ NHẢ PHANH RA CHO NÓ CHẠY
                    agent.isStopped = false; 
                    
                    agent.SetDestination(target.transform.position);
                }
            }
        }
    }

   

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * distance);
        Gizmos.DrawWireSphere(transform.position,radius);
    }

    void FindCrowRangeEnemyBest()
    {
        Collider[] enemies = Physics.OverlapSphere(transform.position, 10f, LayerMask.GetMask("Enemy"));
        int maxE = 0;
        
        for (int i = 0; i < enemies.Length; i++)
        {
            Collider[] tmp = Physics.OverlapSphere(enemies[i].transform.position, 3f, LayerMask.GetMask("Enemy"));
            
            if (tmp.Length > maxE)
            {
                target = enemies[i].GetComponent<Enemy>();
                maxE = tmp.Length; 
            }
        }

    }

    void SetBoom()
    {
        Debug.Log("Damage and Destroy");
        
        Explore();
        SoundManager.instance.PlaySFX_BOOM();
     
        if (agent != null)
        {
            agent.enabled = false;
        }
        
        ReleaseGameobject();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
            SetBoom();
        }
    }

    void Explore()
    {
        int lenght= Physics.OverlapSphereNonAlloc(transform.position,radius,collidersEnemy,LayerMask.GetMask("Enemy"));
        for(int i=0;i<lenght;i++)
        {
            collidersEnemy[i].GetComponent<Enemy>().TakeDamage(damage);
        }

        
        
            effectExplose=objectPoolingManager.GetObject(objectPoolingManager.prefabs[10],
                                                            transform.position,Quaternion.identity)
                                                            .GetComponent<ParticleSystem>();
            
            effectExplose.Play();
            EffectAutoDestroy effect = effectExplose.GetComponent<EffectAutoDestroy>();
            effect.originalPrefab=objectPoolingManager.prefabs[10];
        
    }


    void ReleaseGameobject() => objectPoolingManager.ReleaseGameobject(objectPoolingManager.prefabs[11],
                                                        gameObject);
    
    
}