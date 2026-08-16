using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Pool;

public enum TowerType
{
    CrowBow,
    Canon,
    MachineGun,
    HamerSmashing,
    SpiderNetTower,
    Anti_Air_Harpoon,
    Anti_StealthUnitsFan,

}

public class Tower : MonoBehaviour
{
    public TowerType toweType;
    [Header("Settings Enemy")]
    protected Collider[] collidersEnemies= new Collider[50];
    [SerializeField] protected float range=5f;
    [SerializeField] protected LayerMask layerMaskEnemy;
    [SerializeField] protected LayerMask ShieldAndEnemyLayerMask;
    Shield_Controller shield_Controller;

    [SerializeField] protected float timeColldown=5f;
    protected float attackTimer;

    public Enemy enemy;

    [Header("Settings Tower")]
    Quaternion rotationOrigin;
    [SerializeField] protected Transform towerHead;
    [SerializeField] protected float speedRotation=5f;
    [SerializeField] protected float damage;

    [SerializeField] protected ParticleSystem EffectWhenShoot; // voiws mỗi tháp sẽ có cơ chế kích hoạt riêng
    [SerializeField] float rotateOffsetY=0;
    bool canShot=true; // cuar spider enemy
    bool firstShot=true;
    
   
    Coroutine starcoroutine;

    protected virtual void Start()
    {
            rotationOrigin= towerHead.rotation;
    }

    protected virtual void Update()
    {
        
    }

    protected virtual void FixedUpdate()
    {
        if(canShot==false) return;
        
        if (enemy == null)
        {
             FindEnemyWithRange(); 
             RotateTowerHeadDefaulte();
        }
        else
            if (!CheckDistanceEnemy()||enemy.gameObject.activeSelf==false)
                enemy = null;
            else
            {

                if(enemy.cntStealth>0) // neu enemy dang tang hinh ngung tan cong ngay
                {
                    enemy=null; 
                    return;
                }

                RotateTowerHead();
                if (IsAimingAtTarget() && CanAttackEnemy())
                {
                    Vector3 dir= (enemy.GetTargetCenter() -towerHead.position).normalized;
                    
                    if (Physics.Raycast(towerHead.position, dir, out RaycastHit hit, Mathf.Infinity, ShieldAndEnemyLayerMask, QueryTriggerInteraction.Collide)) // đã lọc cả khiên, lẫn enemy, neeus laf khien tan cong khien den khi nao vo khien moi tan cong enemy
                    {            
                            AttackEnemy(hit);
              
                    }
                }
            }
    }

    protected virtual void AttackEnemy(RaycastHit hit)
    {
        PlayAudioShoot();
        shield_Controller= hit.collider.GetComponent<Shield_Controller>();
        if(shield_Controller!=null)
            shield_Controller.ShieldTakeDame(damage);
        else
            enemy.TakeDamage(damage);

       
    }

    protected virtual bool  CanAttackEnemy()
    {
        float timer= Time.time;
       

        if ((timer > attackTimer + timeColldown)||firstShot)
        {
            attackTimer = timer;
            firstShot=false;
            return true;
        }
        return false;
    }

    protected virtual void RotateTowerHead()
    {
        Vector3 direction =enemy.transform.position-(towerHead.position+Vector3.up*rotateOffsetY);
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        towerHead.rotation=Quaternion.Slerp(towerHead.rotation,lookRotation,speedRotation*Time.deltaTime);  
    }

    void OnDrawGizmos()
    {
        Gizmos.color=Color.red;
        if(enemy!=null)
            Gizmos.DrawRay(towerHead.position+Vector3.up*rotateOffsetY,enemy.transform.position-(towerHead.position+Vector3.up*rotateOffsetY));

        Gizmos.DrawWireSphere(transform.position,range);
    }

    protected private virtual void RotateTowerHeadDefaulte() // quay ve cho cu
    {
         towerHead.rotation=Quaternion.Slerp(towerHead.rotation,rotationOrigin,speedRotation*Time.deltaTime);  
    }

    protected private virtual bool CheckDistanceEnemy()
    {
        if (enemy != null)
        {
            if (Vector3.Distance(transform.position, enemy.transform.position) > range)
                return false;    
            else
                return true;
        }
        return false;
    }

    protected private virtual void FindEnemyWithRange()
    {
        int length = Physics.OverlapSphereNonAlloc(transform.position, range, collidersEnemies, layerMaskEnemy);

        if (length > 0)
        {
            int RandomIndex = Random.Range(0, length);
            enemy = collidersEnemies[RandomIndex].GetComponent<Enemy>();
            if( enemy.cntStealth>0) // nhỡ enemy tàng hình thì phải tìm enemy khác
                enemy=null;

        }
    }






    public virtual float GetRange() => range;

    public void SetCanShot(float time)
    {
        if(starcoroutine!=null)
            StopCoroutine(starcoroutine);
    
       starcoroutine= StartCoroutine(SetCanShotCoroutine(time));
    }

    IEnumerator SetCanShotCoroutine(float time)
    {
        canShot = false;
        yield return new WaitForSeconds(time);
        canShot = true;
    }

    public float GetTimeDuration() =>timeColldown;

    // Thêm hàm này vào để check xem súng ngắm trúng chưa (lệch dưới 5 độ)
    protected virtual bool IsAimingAtTarget()
    {
        if (enemy == null) return false;
        
        Vector3 directionToEnemy = (enemy.GetTargetCenter() - (towerHead.position + Vector3.up * rotateOffsetY)).normalized;
        float angle = Vector3.Angle(towerHead.forward, directionToEnemy);
        
        return angle < 5f; 
    }

    protected void PlayAudioShoot() => SoundManager.instance.PlaySFXShootCrossBow();
}

