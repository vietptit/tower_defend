using System;
using System.Collections;
using DG.Tweening;
using NUnit.Framework.Internal.Commands;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    [SerializeField] Button nextTurn;
    [SerializeField] Canvas loseGameCanvas;
    [SerializeField] Canvas winGameCanvas;
    CanvasGroup canvasGroupLoseGame;
    CanvasGroup canvasGroupWinGame;
    bool isLose=false;
    
    public static InGameUI instance;
    public float time;// sau nay update sau
    public TextMeshProUGUI ThreatText;
    public TextMeshProUGUI Resource;
    public TextMeshProUGUI timeText;
    public  int threatCurrent=0;
  
    public float resourceNum=1000; // sau nay update sau
    
    [Header("Animation move")]
    [SerializeField] float topRectTransform=-262;
    [SerializeField] RectTransform UINextWave;
    private Vector2 originalPositionUINextWave;
    [SerializeField] RectTransform rectTransform;
    bool isStarting;
    bool nextWaveButton=false;
    CardSelector cardSelector;


  
    void OnEnable()
    {
        MainMenuManager.SwitchPlayScreen += HandleSwitchScreen;
    }

    void OnDisable()
    {
        MainMenuManager.SwitchPlayScreen -= HandleSwitchScreen;
    }

    // Tạo một hàm riêng để xử lý event
    private void HandleSwitchScreen()
    {
        Invoke("StartingGameUI", 4f);
    }


    public void UpdateCurentThreat(int number)
    {
        if(isLose) return;
        if (threatCurrent >= 100)
        {

             threatCurrent=100;
             Debug.Log("LoseGame + sound lose game");
            StartCoroutine(VisibleLoseGame());
            isLose=true;
        }
        else
            threatCurrent+=number;

    }

    IEnumerator VisibleLoseGame()
    {
        float t=0;
        loseGameCanvas.gameObject.SetActive(true);
        while (t<1)
        {
            t+=Time.deltaTime;
            canvasGroupLoseGame.alpha=Mathf.Lerp(0,1,t);
            yield return null;

        }
        canvasGroupLoseGame.alpha=1;

    }
    
    public void StartVisibleWinGameCanvas() => StartCoroutine(VisibleWinGame());

    IEnumerator VisibleWinGame()
    {
        float t=0;
        winGameCanvas.gameObject.SetActive(true);
        while (t<1)
        {
            t+=Time.deltaTime;
            canvasGroupWinGame.alpha=Mathf.Lerp(0,1,t);
            yield return null;

        }
        canvasGroupLoseGame.alpha=1;

    }

    public void UpdateResource(int num)
    {
        resourceNum+=num;
    }

    void Awake()
    {
        if(instance==null)
            instance=this;
        else
        {
            Destroy(gameObject);
            return;
        }

    }
    void Start()
    {
        time=60;
        Vector2 currentOffsetMax = rectTransform.offsetMax;
        currentOffsetMax.y = -topRectTransform; 
        rectTransform.offsetMax = currentOffsetMax;
        cardSelector=FindAnyObjectByType<CardSelector>();
        originalPositionUINextWave= UINextWave.anchoredPosition;

        loseGameCanvas.gameObject.SetActive(false);
        canvasGroupLoseGame=loseGameCanvas.GetComponent<CanvasGroup>();
        canvasGroupLoseGame.alpha=0;

        winGameCanvas.gameObject.SetActive(false);
        canvasGroupWinGame=winGameCanvas.GetComponent<CanvasGroup>();
        canvasGroupWinGame.alpha=0;
    }
    void Update()
    {
        time-=Time.deltaTime;
        timeText.text="Time : "+Mathf.RoundToInt(time).ToString()+"s";

        ThreatText.text="THREAT : "+threatCurrent.ToString()+"/"+"100";
        Resource.text="RESOURCE : "+ resourceNum.ToString();
        if (isStarting == true)
        {
            if (time <= 0||nextWaveButton) // khi hết giờ hoặc ấn nextwave thì khởi tạo 1 wave mới
            {
                // Debug.Log("vua vao xuat hienj lkuo");
                time=60;
                nextWaveButton=false;
                disableButtonNextTurn(); // vô hiệu hóa button
                FindFirstObjectByType<WaveManager>().StartWave();
                MoveUI_Timeup(1f);

                
            }
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            MoveBack_UITime(1f);
        }

    }

    public void StartingGameUI() // khi người chơi chọn màn thì ngay lập tức UI sổ xuống, đếm giờ
    {
        if (!isStarting)
        {
            threatCurrent=0;
            whenStart(60f);
            MoveBack_UITime(1); // reset UI time veef lai vi tri cu
            MoveUIDown(1f);
            
            Debug.Log("bắt đầu một wave mới");
            cardSelector.ApplyCardSettings();
        }
    }

    private void MoveUI_Timeup(float duration) // ui time cho di chuyen len tren
    {
        Vector2 targetPosition = new Vector2(156.45f, 341f);
        UINextWave.DOAnchorPos(targetPosition, duration).SetEase(Ease.OutCubic);
    }

    void MoveBack_UITime(float duration) //// ui time cho di chuyen ve cho cu
    {
        UINextWave.DOAnchorPos(originalPositionUINextWave, duration).SetEase(Ease.InCubic);
    }

    public void ButtonNextWave(bool check) // cho vao button
    {
        nextWaveButton=check;
;
    }

    public void whenStart(float duration)
    {
        time=duration;
    }

   void MoveUIDown(float duration)
    {
        isStarting = true;

        DOTween.To(
            () => rectTransform.anchoredPosition.y,  // Get: lấy giá trị Y hiện tại
            x => rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, x), // Set: tạo Vector2 mới
            -300f, // Target
            duration
        ).SetEase(Ease.OutCubic);
    }

    public void MoveUI_Up(float duration) // di chuyen toan bo Ui ve cho cux
    {
        isStarting=false;
        DOTween.To(
            () => rectTransform.anchoredPosition.y,  // Get: lấy giá trị Y hiện tại
            x => rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, x), // Set: tạo Vector2 mới
            0, // Target
            duration
        ).SetEase(Ease.OutCubic);
    }

    public void SetisStartingFalse() => isStarting=false;
    

    void disableButtonNextTurn()
    {
        StartCoroutine(disableButtonNextTurnCO());
    }

    IEnumerator disableButtonNextTurnCO()
    {
        nextTurn.interactable=false;
        yield return new WaitForSeconds(1f);
        nextTurn.interactable=true;
    }



    public float GetReSource() => resourceNum;
    public void SubReSource(float num)
    {
        resourceNum-=num;
    }
    public void SetReSource(float num) => resourceNum=num;
}
