using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySwarm : Enemy
{
    [Header("Jump Settings")]
    [Tooltip("Vẽ đường cong hình Parabol: Bắt đầu ở 0, lên 1 ở giữa, về 0 ở cuối")]
    public AnimationCurve jumpCurve; 
    public float maxHeight = 2f;
    public float jumpDuration = 1.5f; 
    [SerializeField] LayerMask RoadAndDefault; // đường và tile

    private Rigidbody myRigid;
    private bool isReadyToJump = true; 

   
    private float jumpSpeed; 
    private float currentJumpHeight; 
    
   
    private static readonly WaitForSeconds waitPointOne = new WaitForSeconds(0.1f);
    private static readonly WaitForFixedUpdate waitFixed = new WaitForFixedUpdate();

    protected override void Awake()
    {
        base.Awake();
        myRigid = GetComponent<Rigidbody>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (isReadyToJump)
        {
            CalculateJumpParameters();
        }
    }

    protected override void Update()
    {
        base.Update();
        
        if (!isReadyToJump) return; 
        
        // Tối ưu: Các phép toán nhân/chia phức tạp đã được tính sẵn 1 lần, Update giờ siêu nhẹ
        float t = Mathf.Repeat(Time.time * jumpSpeed, 1f);
        
        if (agent != null && agent.enabled)
        {
            agent.baseOffset = jumpCurve.Evaluate(t) * currentJumpHeight;
        }
    }

    public void SetUpByMyBoss(EnemyBoss boss, float scatterForce, List<WavePoint> wavePoints, PortalManager portal, int bossIdx)
    {
        isReadyToJump = false; 
        this.isDying = false;
        if (agent != null) agent.enabled = false; 

        myRigid.isKinematic = false; 
        myRigid.useGravity = true;
        
        
        this.portalManager = portal;
        this.idx = bossIdx; 
        this.health = defaultHealth; 

        this.wavePoints.Clear();
        this.wavePoints.AddRange(wavePoints);
        
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0.5f, Random.Range(-1f, 1f)).normalized;
        myRigid.AddForce(randomDir * scatterForce, ForceMode.Impulse);

        StartCoroutine(WaitToLandCoroutine(boss.transform.position));
    }

   private IEnumerator WaitToLandCoroutine(Vector3 bossPosition)
    {
        yield return waitPointOne;

        while (!Physics.Raycast(transform.position, Vector3.down, 0.6f, RoadAndDefault))
        {
            yield return waitFixed;
        }

        myRigid.isKinematic = true; 
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 2.0f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
        }
        else
        {
            if (NavMesh.SamplePosition(new Vector3(bossPosition.x, transform.position.y, bossPosition.z), out hit, 10f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
            }
        }

        if (agent != null) agent.enabled = true;
        
        // --- ĐOẠN QUAN TRỌNG NHẤT: BẢO QUÁI CHẠY TIẾP TỪ VỊ TRÍ CỦA BOSS ---
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.updateRotation = false;
            agent.speed = speed;
            agent.SetDestination(wavePoints[idx].GetTransform());
        }
        
        CalcuLateTotalDistance(); 
        // -------------------------------------------------------------------

        CalculateJumpParameters();
        isReadyToJump = true; 
    }

  
    private void CalculateJumpParameters()
    {
        float randomHeightMulti = Random.Range(0.5f, 1.2f);
        float randomSpeedMulti = Random.Range(0.8f, 1.2f);
        
       
        jumpSpeed = (1f / jumpDuration) * randomSpeedMulti;
        currentJumpHeight = maxHeight * randomHeightMulti;
    }
}