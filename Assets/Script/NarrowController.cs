using UnityEngine;
using System.Collections.Generic; 

public class NarrowController : MonoBehaviour
{
    [SerializeField] float timeColldown;
    float damage;
    [SerializeField] float returnSpeed = 30f; 
    [SerializeField] float flySpeed = 50f; 
    [SerializeField] Transform originalTransform; 
    [SerializeField] Transform parent;

    [Header("Chain Spawner Settings")]
    [Tooltip("Prefab của MỘT mắt xích (như ảnh 1)")]
    [SerializeField] GameObject chainLinkPrefab; 
    [Tooltip("Khoảng cách giữa tâm mắt xích này đến tâm mắt xích kia")]
    [SerializeField] float linkDistance = 0.5f; 
    [Tooltip("Container chứa các mắt xích cho gọn Hierarchy (có thể bỏ trống)")]
    [SerializeField] Transform chainContainer;

    TowerHarpoon towerHarpoon;
    float _time;
    Enemy enemy;
    float range;

    Vector3 flyDirection; 
    Vector3 hitOffset; 

    public bool isReturning { get; private set; }
    public bool isFlying { get; private set; } 
    public Enemy stuckEnemy => enemy; 

    private List<GameObject> chainPool = new List<GameObject>();

    void Start()
    {
        _time = timeColldown;
        
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    void Update()
    {
        if(enemy!=null)
        {
            if (enemy.gameObject.activeSelf == false)
            {
                enemy=null;
            }
        }

        if (isReturning)
        {
            ReturnToTower();
            UpdateChain(); 
            return;
        }

       
        if (isFlying)
        {
            transform.position += flyDirection * flySpeed * Time.deltaTime;

            if (flyDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(flyDirection);
            }

            
            if (towerHarpoon != null && Vector3.Distance(towerHarpoon.transform.position, transform.position) > (range + 3f))
            {
                isFlying = false;
                StartReturning();
            }
            
            UpdateChain(); 
            return; 
        }

       
        if (enemy != null)
        {
            transform.position = enemy.transform.position + hitOffset;

            
            if (towerHarpoon != null && Vector3.Distance(towerHarpoon.transform.position, enemy.transform.position) > range)
            {
                enemy = null; 
            }
            else
            {
                _time += Time.deltaTime;
                if (_time >= timeColldown)
                {
                    _time = 0;
                    enemy.TakeDamage(damage);
                }
            }
        }
        
        // --- 3. XỬ LÝ RƠI TỰ DO ---
        if (!isFlying && enemy == null)
        {
            if (towerHarpoon != null && transform.parent != parent)
            {
                StartReturning();
            }
        }
        
        UpdateChain();
    }
    

    
    void UpdateChain()
    {
        if (chainLinkPrefab == null || originalTransform == null) return;

        Vector3 startPos = originalTransform.position;
        Vector3 endPos = transform.position;
        Vector3 direction = endPos - startPos;
        float distance = direction.magnitude;
        
        if (distance < 0.1f) 
        {
            foreach (var link in chainPool)
            {
                if (link.activeSelf) link.SetActive(false);
            }
            return;
        }
        
        int requiredLinks = Mathf.FloorToInt(distance / linkDistance);
        Vector3 normalizedDir = direction.normalized;
        Quaternion baseLookRotation = Quaternion.LookRotation(normalizedDir);
        
        while (chainPool.Count < requiredLinks)
        {
            GameObject newLink = Instantiate(chainLinkPrefab, startPos, Quaternion.identity);
            if (chainContainer != null) newLink.transform.SetParent(chainContainer);
            chainPool.Add(newLink);
        }
        
        for (int i = 0; i < chainPool.Count; i++)
        {
            if (i < requiredLinks)
            {
                chainPool[i].SetActive(true);
                Vector3 linkPos = startPos + normalizedDir * (i * linkDistance);
                chainPool[i].transform.position = linkPos;
                
                float zRotation = (i % 2 != 0) ? 90f : 0f;
                chainPool[i].transform.rotation = baseLookRotation * Quaternion.Euler(0, 0, zRotation);
            }
            else
            {
                if (chainPool[i].activeSelf) chainPool[i].SetActive(false);
            }
        }
    }

    void StartReturning()
    {
        isReturning = true;
        isFlying = false;
        transform.SetParent(parent);   
        GetComponent<Collider>().enabled = false; 
    }

    void ReturnToTower()
    {
        transform.position = Vector3.MoveTowards(transform.position, originalTransform.position, returnSpeed * Time.deltaTime);

        Vector3 direction = -1 * (originalTransform.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (Vector3.Distance(transform.position, originalTransform.position) < 0.1f)
        {
            isReturning = false;
            transform.position = originalTransform.position;
            transform.rotation = originalTransform.rotation;
        }
    }

    public void SetUp(Vector3 force, float damage, TowerHarpoon towerHarpoon, float range)
    {
        this.range = range;
        this.damage = damage;
        this.towerHarpoon = towerHarpoon;
        
        isReturning = false;
        isFlying = true; 
        enemy = null;
        _time = timeColldown;
        
        flyDirection = force.normalized; 
        GetComponent<Collider>().enabled = true;
        
        transform.SetParent(null); 
    }

    void OnTriggerEnter(Collider other)
    {
        if (enemy != null || isReturning) return; 

        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyFly"))
        {
            enemy = other.GetComponent<Enemy>();

            if (enemy != null)
            {
                isFlying = false; 
                hitOffset = transform.position - enemy.transform.position; 
                transform.SetParent(null); 
            }
        }
    }
}