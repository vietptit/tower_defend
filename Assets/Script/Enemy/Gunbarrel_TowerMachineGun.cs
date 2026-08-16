using System;
using UnityEngine;

public class Gunbarrel_TowerMachineGun : MonoBehaviour
{
    [SerializeField] Transform bullet;
    [SerializeField] float speed;
    Vector3 tarGetPos;
    [SerializeField] ParticleSystem VfxWhenShot;
    [SerializeField] TrailRenderer trailRenderer;
    [SerializeField] ParticleSystem effectWhenshot;
    bool isShot;
    void Awake()
    {
        trailRenderer=bullet.GetComponent<TrailRenderer>();
        VfxWhenShot.transform.position=transform.position;
        bullet.position=transform.position;
    }

    public void setUp(Vector3 targetPos)
    {
        isShot=true;
        bullet.position=transform.position;
        tarGetPos=targetPos;
        trailRenderer.enabled=true;
        effectWhenshot.transform.position=transform.position;
        effectWhenshot.Play();
    }

    void Update()
    {
        if (isShot)
        {
            bullet.transform.position=Vector3.MoveTowards(bullet.position,tarGetPos,speed*Time.deltaTime);
            if(Vector3.Distance(bullet.position, tarGetPos) < 0.1f)
            {
                VfxWhenShot.transform.position=tarGetPos;
                trailRenderer.enabled=false;
                bullet.position=transform.position;
                isShot=false;
                VfxWhenShot.Play();
            }
        }
    }

}
