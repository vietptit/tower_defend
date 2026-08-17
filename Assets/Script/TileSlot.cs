using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class TileSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    // CÁC BIẾN ĐÃ ĐƯỢC TỐI ƯU HIỆU NĂNG
    private MeshRenderer meshRenderer;
    private MeshFilter meshFilter;
    
    [Header("Tile Data")]
    public int tileID = 0; // ID dùng để nhận diện loại Tile khi xuất ra ma trận số

    EditorManager editorManager;
    bool isUp = false;
    
    [HideInInspector]
    public bool isClick = false;

    bool isOccupied = false;
    MainMenuManager mainMenuManager;
    Renderer myRenderer;

    void Awake()
    {
        // Lấy Component 1 lần duy nhất khi vừa sinh ra để tối ưu vòng đời game
        meshRenderer = GetComponent<MeshRenderer>();
        meshFilter = GetComponent<MeshFilter>();
        myRenderer = GetComponent<Renderer>();
    }

    void Start() 
    {
        
        mainMenuManager = MainMenuManager.instance;
        if (editorManager == null)
        {
            editorManager = GetComponentInParent<EditorManager>();
        }
    }

    public void SetUp(EditorManager e)
    {
        editorManager = e;
    }


    public void SwitchTile(GameObject tileHolder)
    {
        // Gán layer
        gameObject.layer = tileHolder.layer;

        if (meshFilter == null) meshFilter = GetComponent<MeshFilter>();
        if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
        
        // Xóa các object con (như vật thể trang trí) của Tile cũ
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
        
        MeshFilter holderFilter = tileHolder.GetComponent<MeshFilter>();
        MeshRenderer holderRenderer = tileHolder.GetComponent<MeshRenderer>();
        
        // Xử lý Collider
        BoxCollider holderColider = tileHolder.GetComponent<BoxCollider>();
        MeshCollider mesh_holderCollider = tileHolder.GetComponent<MeshCollider>();
        
        Collider myCollider = GetComponent<Collider>();
        if (myCollider != null)
        {
            DestroyImmediate(myCollider);
        }

        if (holderColider != null)
        {
            BoxCollider myBoxcollider = gameObject.AddComponent<BoxCollider>();
            myBoxcollider.center = holderColider.center;
            myBoxcollider.size = holderColider.size;
        }       

        // Đổi ngoại hình (Áo mới)
        if (holderFilter != null && holderRenderer != null)
        {
            meshFilter.sharedMesh = holderFilter.sharedMesh;
            meshRenderer.sharedMaterials = holderRenderer.sharedMaterials;
        }
        else
        {
            Debug.LogWarning($"GameObject {tileHolder.name} bị thiếu MeshFilter hoặc MeshRenderer!");
        }

        // Cập nhật Mesh Collider nếu có
        if (mesh_holderCollider != null)
        {
            MeshCollider newMeshCollider = gameObject.AddComponent<MeshCollider>();
            newMeshCollider.convex = mesh_holderCollider.convex;
        }
        
        // Copy các object con từ Prefab mẫu sang Tile này
        for (int i = 0; i < tileHolder.transform.childCount; i++)
        {
            Transform childToCopy = tileHolder.transform.GetChild(i);
            Instantiate(childToCopy.gameObject, transform);
        }
    }

    public void RotateTile(bool rotateLeft)
    {
        if (!rotateLeft)
        {
            transform.Rotate(new Vector3(0, 90, 0));
        }
        else
        {
            transform.Rotate(new Vector3(0, -90, 0));
        }
    }

    public void MoveOffsetUP(float yOffset)
    {
        transform.position += new Vector3(0, yOffset, 0);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (editorManager == null || mainMenuManager == null) return;
        if (isOccupied || editorManager.isRunningAnimation||mainMenuManager.typeMenu.Equals(TypeMenu.Menu)) return; 
        
        // Nhô lên khi rê chuột vào (trừ đường đi)
        if (!isUp && !gameObject.layer.Equals(LayerMask.NameToLayer("Road")))
        {
            isUp = true;
            MoveTileDown_or_UP(1f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (editorManager == null || mainMenuManager == null) return;
        if (isOccupied || editorManager.isRunningAnimation||mainMenuManager.typeMenu.Equals(TypeMenu.Menu)) return; 
        if (isClick) return; // Đã click thì đứng yên
        
        // Hạ xuống khi chuột rời đi
        if (isUp && !gameObject.layer.Equals(LayerMask.NameToLayer("Road")))
        {
            isUp = false;
            MoveTileDown_or_UP(0);
        }
    }

    public void MoveTileDown_or_UP(float Y)
    {
        Vector3 target = transform.position;
        target.y = Y;
    
        transform.DOKill();
        transform.DOMove(target, 0.5f); 
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (editorManager == null || mainMenuManager == null) return;
        if(SoundManager.instance!=null)
            SoundManager.instance.PlayAudioPound();
        if (isOccupied || editorManager.isRunningAnimation||mainMenuManager.typeMenu.Equals(TypeMenu.Menu)) return; 
        if (gameObject.layer.Equals(LayerMask.NameToLayer("Road"))) return; // Block click nếu là đường hoặc đã bị chiếm
        
        CardRowManager cardRowManager = FindFirstObjectByType<CardRowManager>();
        
        if (!isClick)
        {
            isClick = true;
            editorManager.SetCurrentTile(this);
            MoveTileDown_or_UP(1);

            if(mainMenuManager.typeMenu.Equals(TypeMenu.PLAY)) // khi ma play thi moi hien ui
                cardRowManager.SetUp();
        }
        else
        {
            InitialTileSlotGroup(cardRowManager);
        }
    }

    private void InitialTileSlotGroup(CardRowManager cardRowManager)
    {
        

        isClick = false;
        MoveTileDown_or_UP(0);
        cardRowManager.MoveDown();
        editorManager.SetCurrentTile(null);
    }

    public void SetOccupied(bool b)
    {
        isOccupied = b;
        if (b)
        {
            CardRowManager cardRowManager = FindFirstObjectByType<CardRowManager>();
            InitialTileSlotGroup(cardRowManager);
        }
    }

   public void HideInstantly()
    {
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true); 
        foreach (Renderer r in allRenderers)
        {
            foreach (Material mat in r.materials)
            {
              
                if (mat.HasProperty("_DissolveProgress"))
                {
                    mat.SetFloat("_DissolveProgress", 1f);
                }
            }
        }
    }

    public void SetDissolveRightToLeft(float timeDuration)
    { 
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in allRenderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_DissolveProgress"))
                {
                    mat.DOKill(); 
                    mat.SetFloat("_DissolveProgress", 0f);
                    mat.DOFloat(1f, "_DissolveProgress", timeDuration);
                }
            }
        }
    }

    public void SetDissolveLeftToRight(float timeDuration)
    {
        Renderer[] allRenderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in allRenderers)
        {
            foreach (Material mat in r.materials)
            {
                if (mat.HasProperty("_DissolveProgress"))
                {
                    mat.DOKill();
                    mat.SetFloat("_DissolveProgress", 1f); 
                    mat.DOFloat(0f, "_DissolveProgress", timeDuration);
                }
            }
        }
    }

    public Tween DoLocaly(float y) => transform.DOLocalMoveY(y,.3f);


}