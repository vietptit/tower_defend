using System.Collections.Generic;
using DG.Tweening;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;


public enum ScreenState
{
    Menu,
    Play,
    Other
}

public class EditorManager : MonoBehaviour
{
    public static EditorManager instance;
    public TileSlot prefabTile;
    [SerializeField] int widthNum;
    [SerializeField] int length;
    public List<TileSlot> tileSlots;
    
    TileSlot currentTile; 
    [SerializeField] float yPosDown = -10;
    // [SerializeField] float yDefault = 0;
    MainMenuManager mainMenuManager;
    Sequence s; 
    public List<PortalManager> Portals= new List<PortalManager>();
    public MainHouse castle;
    [SerializeField] float singleTileDuration=.5f;
    float staggerTime;
    NavMeshSurface navMeshSurface;
    [SerializeField] NavMeshSurface navMeshSurfaceFotBotSpider; // navmesh dành riêng cho tháp
    public bool isRunningAnimation{get;private set;}
    
    void Awake()
    {
        if(instance==null)
        {
            instance=this;

        }
        else
        {
            Destroy(gameObject);
            return;
        }
        mainMenuManager=MainMenuManager.instance;
    
        navMeshSurface= GetComponent<NavMeshSurface>();
    }

    void OnEnable()
    {
       LevelController.SwitchLevel+=UpdateAnimationTileSlotsDown;
    }

    void OnDisable()
    {
        LevelController.SwitchLevel-=UpdateAnimationTileSlotsDown;
    }
    void Start()
    {
        
        DOTween.SetTweensCapacity(1000, 100);

        if (Test.instance != null)
        {
         
            return; // nếu là scene test thì ko cần hoạt ảnh làm j cho tốn time
        }
        
        for (int i = 0; i < tileSlots.Count; i++)
        {  
            tileSlots[i].transform.localPosition = new Vector3(
                tileSlots[i].transform.localPosition.x, 
                yPosDown, 
                tileSlots[i].transform.localPosition.z
            );
        }
        foreach(var hit in Portals) 
        {
            hit.transform.localPosition= new Vector3(hit.transform.localPosition.x,-6f,hit.transform.localPosition.z);
        }
        castle.transform.localPosition= new Vector3(castle.transform.localPosition.x,-6f,castle.transform.localPosition.z);
        UpdateAnimationTileSlotsUp();
    }
  
    void UpdateAnimationTileSlotsDown(string newLevelNext="")
    {
        if (s != null && s.IsActive()) s.Kill(); 
        
        staggerTime = (CameraController.instance.transitionDuration - singleTileDuration) / (tileSlots.Count - 1);
       
        
        s = DOTween.Sequence(); 
        s.AppendCallback(() => isRunningAnimation=true);

        foreach(var hit in Portals) 
        {
            s.Insert(0f, hit.transform.DOLocalMoveY(-10, 0.3f));
        }
        s.Insert(0f,castle.transform.DOLocalMoveY(-10,.3f));

        for (int i = 0; i < tileSlots.Count; i++)
        {       
            float delayTime = 0.3f + (i * staggerTime); 
            TileSlot currentSlot = tileSlots[i]; 
            
            s.InsertCallback(delayTime, () => currentSlot.SetDissolveRightToLeft(singleTileDuration));
            
            float dropDelay = delayTime + singleTileDuration ;
            s.Insert(dropDelay, currentSlot.transform.DOLocalMoveY(yPosDown, singleTileDuration * 0.2f).SetEase(Ease.InSine));
        }

        s.AppendCallback(() => isRunningAnimation=false);
        
        s.OnComplete(() => 
        {
            if(!newLevelNext.Equals(""))
                UpDateAnimationNextLevel(newLevelNext);
            
            Debug.Log("Đã kéo xuống xong toàn bộ (Cổng trước, Gạch sau)!");
        });
    }

    public void UpdateAnimationTileSlotsUp()
    {
        
        staggerTime=(CameraController.instance.transitionDuration-singleTileDuration)/(tileSlots.Count-1);
        if (s != null && s.IsActive()) s.Kill(); 
        s = DOTween.Sequence(); 
        s.AppendCallback(() => isRunningAnimation=true);
        for (int i = 0; i < tileSlots.Count; i++)
        {       
            TileSlot currentSlot = tileSlots[i]; 
            currentSlot.HideInstantly(); 
            s.Insert(i * staggerTime, currentSlot.transform.DOLocalMoveY(0, 0.1f));
            s.InsertCallback(i * staggerTime, () => currentSlot.SetDissolveLeftToRight(singleTileDuration));
        }
        
        foreach(var hit in Portals) 
        {
            s.Insert(staggerTime*tileSlots.Count+singleTileDuration, hit.transform.DOLocalMoveY(0, 1f));
        }
        s.Insert(staggerTime*tileSlots.Count+singleTileDuration,castle.transform.DOLocalMoveY(0,1f));

        s.AppendCallback(() => isRunningAnimation=false);
        
        s.OnComplete(() => 
        {
            Debug.Log("Đã thả xuống xong! Bắt đầu gọi sự kiện khác...");
            foreach(var hit in Portals)
            {
                hit.transform.DOLocalMoveY(0,.3f);
            }
            if(mainMenuManager.typeMenu.Equals(TypeMenu.Menu))
                mainMenuManager.SetActiveMainMenuUI();
            else if(mainMenuManager.typeMenu.Equals(TypeMenu.PLAY))
            {
                BuildNavMesh();
            }
        });


    }
    

    


    [ContextMenu("UpDateTileSlot")]
    void UpDateTileSlot()
    {
        DesTroyTileSlot();
        for(int i = 0; i < widthNum; i++)
        {
            for(int j = 0; j < length; j++)
            {
                TileSlot newTile = (TileSlot)PrefabUtility.InstantiatePrefab(prefabTile, transform);
                newTile.transform.position = new Vector3(i, 0, j);
                newTile.transform.rotation = Quaternion.identity;
                newTile.SetUp(this);
                tileSlots.Add(newTile);
            }
        }

        for(int i = 0; i < tileSlots.Count; i++)
        {
            tileSlots[i].name = "TileSlots_" + i.ToString();
        }
    }

    [ContextMenu("Reset")]
    public void DesTroyTileSlot()
    {
        for (int i = tileSlots.Count - 1; i >= 0; i--)
        {
            if (tileSlots[i] != null)
            {
                DestroyImmediate(tileSlots[i].gameObject); 
            }
        }
        tileSlots.Clear();
    }

    public void SetCurrentTile(TileSlot tileSlot)
    {
        if(currentTile != null)
            currentTile.MoveTileDown_or_UP(0);
       
        currentTile = tileSlot;
    }
    
    public TileSlot GetCurrentTile() => currentTile;

    void UpDateAnimationNextLevel(string newLevelNext)
    {
        if(Test.instance==null)
            SceneController.instance.LoadLevel(newLevelNext); // move down owr trong metho nay luon va updateanimation
        
        

    }

    public void MoveDown()
    {
        Debug.Log("moveDownnnnn");
        for (int i = 0; i < tileSlots.Count; i++)
        {
            tileSlots[i].transform.localPosition = new Vector3(
                tileSlots[i].transform.localPosition.x,
                yPosDown,
                tileSlots[i].transform.localPosition.z
            );
        }
    }

    public void AddPortal(PortalManager portalManager)=> Portals.Add(portalManager);
   public void ClearPortal()
    {
        if (Portals.Count == 0)
        {
            Portals.AddRange(FindObjectsByType<PortalManager>(FindObjectsSortMode.None));
        }
        for(int i = Portals.Count - 1; i >= 0; i--)
        {
            if (Portals[i] != null)
            {
                if (Application.isPlaying) Destroy(Portals[i].gameObject);
                else DestroyImmediate(Portals[i].gameObject);
            }
        }
        Portals.Clear();
    }
    public void SetCastle(Vector3 pos, float yRot)
    {   
        Debug.Log("load pos castle");
        castle.transform.position=pos+Vector3.down*40f;
        castle.transform.eulerAngles=new Vector3(0,yRot,0);
    }
            
    public void BuildNavMesh()
    {
        navMeshSurface.BuildNavMesh();
        navMeshSurfaceFotBotSpider.BuildNavMesh();
    }
}