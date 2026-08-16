using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class CardRowManager : MonoBehaviour
{
    [SerializeField] AnimationCurve curve;
     float spacing=1f;
    [SerializeField] float heightMultiplier=50f;
    [SerializeField] float rotateMultiplier=15f;
    public Vector3 defaultPos;


    [SerializeField] List<VisualCard>cards= new List<VisualCard>();


    void Awake()
    {
        defaultPos= transform.localPosition;
        Vector3 target=transform.localPosition;
        target.y-=350f;
        transform.localPosition=target; // vuawf vào cho xuống xưới luôn
    }

    public void SetUpCard(List<VisualCard>visualCards)
    {
        cards.Clear();
        cards.AddRange(visualCards);
    }
    void Start()
    {
        cards.AddRange(GetComponentsInChildren<VisualCard>()) ;
    }

    void FixedUpdate()
    {
        ArrangeUi();
    }


    void ArrangeUi()
    {
        
        
        float totalWith= (cards.Count-1)* spacing;
        float startX= -totalWith/2;
        for(int i = 0; i < cards.Count; i++)
        {
            float t= cards.Count>1? 1.0f*i/cards.Count : .5f;          
            float posX= startX+ i*spacing;            
            float posY= curve.Evaluate(t)*heightMultiplier;          
            cards[i].transform.localPosition=new Vector3(posX,posY,0);
            

            float rotZ= (0.5f-t)*rotateMultiplier;
            cards[i].transform.rotation= Quaternion.Euler(0,0,rotZ);
        }
    }
    public void SetUp()
    {
       
        Sequence s = DOTween.Sequence(); 
        s.Append(transform.DOLocalMove(defaultPos,.3f).SetEase(Ease.Linear));
        if(spacing>1) return;
        s.Append(DOTween.To(() => 1f, x => spacing = x, 225f, 0.5f).SetEase(Ease.InOutSine));
        
    }

    
    public void MoveDown()
    {   
        Sequence s = DOTween.Sequence(); 
        s.Append(transform.DOLocalMoveY(defaultPos.y - 350f, 0.1f).SetEase(Ease.InOutSine));
        s.AppendCallback(()=>spacing=1);

    }
}