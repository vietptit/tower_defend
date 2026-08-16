using DG.Tweening;
using UnityEngine;

public class TowerCanon : Tower
{
    
    [SerializeField] GameObject gun_barrel;
    
    [Header("Bullet setting")]
  
    [SerializeField] float durationButtet;
    [SerializeField] GameObject barrel;
    private Vector3 gravity;
    

    protected override void Start()
    {
        base.Start();
        gravity=Physics.gravity;
    }
    protected override void RotateTowerHead()
    {
        Vector3 direction = enemy.transform.position - towerHead.position;

        direction.y = 0f; 
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        towerHead.rotation = Quaternion.Slerp(towerHead.rotation, lookRotation, speedRotation * Time.deltaTime);
        
    }

    protected override bool IsAimingAtTarget()
    {
        return true;
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (enemy == null&&gun_barrel.transform.localRotation!=default)
        {
            gun_barrel.transform.DOLocalRotate(default,1f);
        }

    }

    protected override void AttackEnemy(RaycastHit hit)
    {
        Invoke(nameof(DelayShootCanon), 0.2f);
        Debug.Log("Rotate");
        Sequence s = DOTween.Sequence();
        s.Append(RoTateGun_barrel());
        s.AppendCallback(TrajectoryBullet);
        
    }
    private void DelayShootCanon() => SoundManager.instance.PlaySFXShootCanonBow();

    Tween RoTateGun_barrel() => gun_barrel.transform.DOLocalRotate(new Vector3(-45,0),1f).SetEase(Ease.OutSine);
    
    

    void TrajectoryBullet()
    {
        
        BulletController tmp=ObjectPoolingManager.instance.GetObject(ObjectPoolingManager.instance.prefabs[9],
                                                                    barrel.transform.position,
                                                                        Quaternion.identity).GetComponent<BulletController>();

        Vector3 velocity=(enemy.GetTargetCenter()-barrel.transform.position)/durationButtet-1f/2f*gravity*durationButtet;
        tmp.SetUP(velocity,damage);
        Debug.Log("Kich hoat");
        
        EffectWhenShoot?.Play(); // kich hoat hieu ung ban
        
    }
        
    
}
