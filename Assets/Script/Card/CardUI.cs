using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; 

public class CardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Setting idle card")]
    [SerializeField]  float tiltSpeedIdle=15f;
    [SerializeField] float idxRandom=1f;

    [Header("Setting hover card")]
    [SerializeField] float smoothSpeed=10f;
    bool isHover=false;
    Quaternion target;
    RectTransform rectTransform;

    void Start()
    {
        rectTransform=GetComponent<RectTransform>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHover=true;
        Vector3 target=transform.localPosition;
        target.y+=20f;
        transform.DOLocalMoveY(target.y,.1f).SetEase(Ease.Linear);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHover=false;
        Vector3 target=transform.localPosition;
        target.y-=20f;
        transform.DOLocalMoveY(0,.1f).SetEase(Ease.Linear);
    }

    void Update()
    {
        if (isHover)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,Mouse.current.position.ReadValue(),null,out local);

            float nomolizeX= Mathf.Clamp(local.x/(rectTransform.rect.width/2),-1,1)*smoothSpeed;
            float nomolizeY= Mathf.Clamp(local.y/(rectTransform.rect.height/2),-1,1)*smoothSpeed;

            target=Quaternion.Euler(-nomolizeY,nomolizeX,0);
        }
        else
        {
            float pitch= Mathf.Sin(Time.time+transform.parent.GetSiblingIndex()*idxRandom)*tiltSpeedIdle;
            float yaw=Mathf.Cos(Time.time+transform.parent.GetSiblingIndex()*idxRandom)*tiltSpeedIdle;
            target=Quaternion.Euler(pitch,yaw,0);
        }
        transform.localRotation=target;
    }
}