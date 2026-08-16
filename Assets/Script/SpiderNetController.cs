using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpiderNetController : MonoBehaviour
{
    [SerializeField] Animate_TowerHammer_Wire[] animate_TowerHammer_Wires;
    public GameObject spiderBotPrefab;
     VisualCard visualCard;
    int idx=0;

    void Start()
    {
        visualCard=GetComponentInParent<VisualCard>();
        if(visualCard!=null)    return;
        foreach(var hit in animate_TowerHammer_Wires)
        {
            if (!hit.GetBoolHaveSpiderBot())
            {
                hit.SetBoolHaveSpiderBot(true);
                SpiderBotController sp=ObjectPoolingManager.instance.GetObject(spiderBotPrefab,transform.position)
                                                                        .GetComponent<SpiderBotController>();
                sp.SetUp(hit);
            }
        }
    }

    
    public void ReleasingSpiders()
    {
        
        animate_TowerHammer_Wires[idx].Anim(2f);
        idx++;
        if (idx >= animate_TowerHammer_Wires.Length)
        {
            idx=0;
        }
    }
}
