using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [HideInInspector] public GameObject originalPrefab; // Lưu trữ khóa của Pool

    public int id;
    [SerializeField] protected float health = 10f;
    protected float defaultHealth;
    [SerializeField] protected LayerMask RoadLayer;
    [SerializeField]protected float turnSpeed=5f;
    [SerializeField] protected float speed=4f;

    protected PortalManager portalManager; // coong chiu trach nhiem
    protected NavMeshAgent agent;  

    protected List<WavePoint>wavePoints= new List<WavePoint>();

    public int cntStealth{get;private set;}
  
    public Dictionary<MeshRenderer, Material[]> originalMaterial= new Dictionary<MeshRenderer, Material[]>();
    public List<MeshRenderer> meshes= new List<MeshRenderer>();
    protected int idx=0;

    protected float totalDistance=0;
    protected float currentDistance=0;
    [SerializeField] int money=2;

    protected bool isDying = false;
     GameObject effectEnemyDie;
    Coroutine coroutineSlow;
    protected virtual void Awake()
    {
       agent = GetComponent<NavMeshAgent>();
        meshes.AddRange(GetComponentsInChildren<MeshRenderer>());
        foreach(MeshRenderer mesh in meshes)
        {
            Material[] materials= mesh.sharedMaterials;
            originalMaterial.Add(mesh,materials);
        }
        defaultHealth=health;
    }

    void Start()
    {
        
    }
    public virtual void SetUP(List<WavePoint> wp, PortalManager portal)
    {   
        portalManager = portal;
        wavePoints.Clear();
        wavePoints.AddRange(wp);
        
        
        SetStealth(false);
        idx = 0;
        
        health = defaultHealth;
        isDying=false;
        
        agent.enabled = true;
        
        // Đảm bảo agent đã nằm trên NavMesh thì mới gọi lệnh SetDestination
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.updateRotation = false;
            agent.speed = speed;
            agent.SetDestination(wavePoints[idx].GetTransform());
        }

        CalcuLateTotalDistance();
    }

    
    protected virtual void OnEnable()
    {

    }

    protected void CalcuLateCurrentlDistance()
    {
        // curentDistance = Vector3.Distance(transform.position, wavePoints[idx + 1].GetTransform());

        // for (int i = idx + 2; i < wavePoints.Count; i++)
        // {
        //     curentDistance += Vector3.Distance(wavePoints[idx].GetTransform(), wavePoints[idx - 1].GetTransform());

        // }
        if(idx<1||idx>=wavePoints.Count)   return;


        currentDistance=totalDistance-Vector3.Distance(wavePoints[idx].GetTransform(),wavePoints[idx-1].GetTransform())+
                        Vector3.Distance(transform.position, wavePoints[idx].GetTransform());
    }

    protected void CalcuLateTotalDistance()
    {
        for (int i = 1; i < wavePoints.Count; i++)
        {
            totalDistance += Vector3.Distance(wavePoints[i].GetTransform(), wavePoints[i - 1].GetTransform());

        }
    }

    protected virtual void FixedUpdate()
    {
        
    }

    protected virtual void Update()
    {
        // BẢO VỆ LỖI ĐỎ: Nếu quái đang tắt, hoặc agent chưa đứng trên NavMesh -> Dừng lại, không chạy code bên dưới
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        CalcuLateCurrentlDistance();
        UpdateRotationSmarter();

       
        float distanceToDestination = agent.remainingDistance;
        
        if (idx < wavePoints.Count - 1 && (distanceToDestination <= .01f || totalDistance > currentDistance))
        {
            if (idx > 0)
            {
                totalDistance -= Vector3.Distance(wavePoints[idx].GetTransform(), wavePoints[idx - 1].GetTransform());
            }
            idx++;
            
            // Đảm bảo agent vẫn an toàn trước khi set điểm mới
            if (agent.isOnNavMesh) 
            {
                agent.SetDestination(wavePoints[idx].GetTransform());
            }
        }
    }

    private void UpdateRotationSmarter()
    {
        if (idx >= wavePoints.Count) return;

        
        Vector3 dir = agent.desiredVelocity;

        
        if (dir.sqrMagnitude > 0.1f)
        {
            
            Vector3 groundNormal = Vector3.up; 
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 50f, RoadLayer))
            {
                groundNormal = hit.normal; 
            }

            
            Vector3 forwardOnSlope = Vector3.ProjectOnPlane(dir, groundNormal);

            if (forwardOnSlope != Vector3.zero)
            {
                
                Quaternion targetRot = Quaternion.LookRotation(forwardOnSlope, groundNormal);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
        }
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;

        Die();
    }

    protected virtual void Die()
    {
        if (health <= 0 && isDying == false)
        {
            SoundManager.instance.PlaySFXEnemyDie();

            isDying = true;
             effectEnemyDie=ObjectPoolingManager.instance.GetObject(ObjectPoolingManager.instance.prefabs[0],
                                                                transform.position,Quaternion.identity,
                                                                    ObjectPoolingManager.instance.transform);
            
            ObjectPoolingManager.instance.ReleaseGameobject(originalPrefab, gameObject);
            agent.enabled=false;
     
        }
    }

   
    protected virtual void UpDateUIGame()
    {
       
        InGameUI inGameUI = FindAnyObjectByType<InGameUI>();
        inGameUI?.UpdateResource(money);
    }

    void OnDisable()
    {
        // Lấy tất cả các object con đang cắm trên người quái có chứa script NarrowController
        NarrowController[] stuckArrows = GetComponentsInChildren<NarrowController>();
        
        
        foreach (NarrowController arrow in stuckArrows)
        {
            arrow.transform.SetParent(null);
        }

        // Cập nhật UI và PortalManager như cũ
        UpDateUIGame();
        if (portalManager != null)
        {
            portalManager.RemoveEnemy(this);
        }
    }

    public Vector3 GetTargetCenter() =>transform.position + Vector3.up * .2f;


    public void SetStealth(bool b, Material transparentMaterial=null)
    {   
        
        int previousCnt = cntStealth; 

        cntStealth += b ? 1 : -1;
        
      

        if (cntStealth < 0) cntStealth = 0;

        if ((previousCnt > 0 && cntStealth > 0) || (previousCnt == 0 && cntStealth == 0))
        {
            return; 
        }


        bool isNowStealth = cntStealth > 0;

        foreach (MeshRenderer mesh in meshes)
        {
            if (mesh == null) continue; 

            if (isNowStealth)
            {
                int matCount = originalMaterial[mesh].Length;
                Material[] stealthMats = new Material[matCount];
                for (int i = 0; i < matCount; i++)
                {
                    if(transparentMaterial!=null)
                        stealthMats[i] = transparentMaterial;
                }
                
                mesh.materials = stealthMats;
            }
            else
            {
                if (originalMaterial.TryGetValue(mesh, out Material[] origMats))
                {
                    mesh.materials = origMats;
                }
            }
        }
    }

    public void SetSlowed(float timeSlow,float percentSlow)
    {
        if (!gameObject.activeInHierarchy) return;
        if(coroutineSlow!=null)
            StopCoroutine(coroutineSlow);

        coroutineSlow=StartCoroutine(SLowed(timeSlow, percentSlow));
    }

    IEnumerator SLowed(float timeSlow,float percentSlow)
    {
        agent.speed=speed*(1-percentSlow);
        yield return new WaitForSeconds(timeSlow);
        agent.speed=speed;
    }
}