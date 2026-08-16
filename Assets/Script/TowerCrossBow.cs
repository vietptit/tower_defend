
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TowerCrossBow : Tower
{
   [SerializeField] Transform HeadRotor;
    [SerializeField] float BeginPositionRotor=-0.2f;
    [SerializeField] float EndPositionRotor=0.2f;
    [SerializeField] LineRenderer trajectory;
    [SerializeField] Transform barrel;
    [SerializeField] float timeDurationLineRenderer=0.1f;
    bool activeLine;

    protected override void Start()
    {
        base.Start();
        Vector3 tmp=HeadRotor.localPosition;
        tmp.z=BeginPositionRotor;
        HeadRotor.localPosition=tmp;
    }
    protected override void AttackEnemy(RaycastHit hit)
    {
        base.AttackEnemy(hit);
        VisualizeTrajectory(hit.point);
        StartCoroutine(MoveBeginToEndRotor(timeColldown,EndPositionRotor,BeginPositionRotor));
    }
//
    protected override void Update()
    {
        trajectory.SetPosition(0,barrel.position); // caapj nhat vi tris tia dan

        if(activeLine)  trajectory.gameObject.SetActive(true);
        else trajectory.gameObject.SetActive(false);
    }


    private IEnumerator MoveBeginToEndRotor(float duration,float BeginPositionRotor, float EndPositionRotor)
    {
        float t=0;
        Vector3 tmp=HeadRotor.localPosition;
        while (t < duration)
        {
            t+=Time.deltaTime;
            tmp.z=Mathf.Lerp(BeginPositionRotor,EndPositionRotor,t/duration);
            HeadRotor.localPosition= tmp;
            yield return null;
        }
        tmp.z=EndPositionRotor;
        HeadRotor.localPosition=tmp;
    }

    
    void VisualizeTrajectory(Vector3 hit)
    {
        activeLine=true;
        
        
        trajectory.SetPosition(1,hit);
        Invoke(nameof(DisableLine),timeDurationLineRenderer);
     
    }


    void DisableLine()
    {
        activeLine=false;
    }

}
