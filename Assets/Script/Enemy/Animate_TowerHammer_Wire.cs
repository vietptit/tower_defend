
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animate_TowerHammer_Wire : MonoBehaviour
{
   [SerializeField] Transform hammerHandle;
   [SerializeField] Transform hammerHandleRef;
    [SerializeField] float yScaleDedault=0;
   [SerializeField] float targetyScale; 
    [SerializeField] ParticleSystem effectTowerHammerHit;
    Coroutine coroutine;
    [Header("Setting for spider_tower")]
    bool haveSpiderBot;
    [SerializeField] bool isSpiderTower;
    [SerializeField] SpiderBotController spiderBotPrefab;

    [SerializeField] Transform ChillHammerHadle; // cais nafy chuwax chays cho nhện

    void Awake()
    {
        transform.localScale=new Vector3(transform.localScale.x,
                                        yScaleDedault, transform.localScale.z);
    }
    // void Update()
    // {
    //     if (Keyboard.current.bKey.wasPressedThisFrame)
    //     {
            
    //         Anim(1f);
            
    //     }
    // }
    void FixedUpdate()
    {
        hammerHandleRef.position=hammerHandle.position;
    }

    public void Anim(float _time)
    {
        if(coroutine!=null) StopCoroutine(coroutine);
        coroutine=StartCoroutine(IncreareScale(_time));
    }

    IEnumerator IncreareScale(float _time)
    {
        float t=0;
        

        while (t<.2f) // maast 1s ddeer ha xuong
        {
            t+=Time.deltaTime;
            transform.localScale= Vector3.Lerp(new Vector3(transform.localScale.x,
                                                yScaleDedault,transform.localScale.z),
                                            new Vector3(transform.localScale.x,
                                                targetyScale,transform.localScale.z),t/.2f);
            yield return null;
        }
        transform.localScale= new Vector3(transform.localScale.x,
                                                targetyScale,transform.localScale.z);

        

        if(effectTowerHammerHit!=null)
            effectTowerHammerHit.Play();
        t=0;
        float tmp=_time-.2f;
        while (t<tmp)
        {
            t+=Time.deltaTime;
            transform.localScale= Vector3.Lerp(new Vector3(transform.localScale.x,
                                                targetyScale,transform.localScale.z),
                                            new Vector3(transform.localScale.x,
                                                yScaleDedault,transform.localScale.z),t/tmp);
            yield return null;
        }

        transform.localScale= new Vector3(transform.localScale.x,
                                                yScaleDedault,transform.localScale.z);


        if (isSpiderTower)
        {
            if (!haveSpiderBot)
            {
                SpiderBotController bot= ObjectPoolingManager.instance.GetObject(spiderBotPrefab.gameObject,default)
                                                                .GetComponent<SpiderBotController>();
                haveSpiderBot=true;
                bot.SetUp(this);
            }
        }
        
    }

    public bool GetBoolHaveSpiderBot() => haveSpiderBot;
    public void SetBoolHaveSpiderBot(bool b)=> haveSpiderBot=b;
    public Transform GetTransforRefChild() => ChillHammerHadle.transform; 

}
