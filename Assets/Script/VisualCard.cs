using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class VisualCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public TowerType towerType; 
    InGameUI inGameUI;
    [SerializeField] Tower prefab;
    [SerializeField] Material materialTransparent;
    [SerializeField] Vector3 offset = new Vector3(0, .5f, 0);
    [SerializeField] float cost;
    public Tower preView { get; private set; }
    EditorManager editorManager;
    TowerAttackRadiusDisplay towerAttackRadiusDisplay;

    private bool isPreviewing = false; 

    
    private float scrollCooldown = 0.15f; 
    private float lastScrollTime = 0f;
    public bool isRotating{get;private set;}

    void Awake()
    {
        SetupPreview();
    }

    void Start()
    {
        editorManager = FindFirstObjectByType<EditorManager>();
        towerAttackRadiusDisplay = FindAnyObjectByType<TowerAttackRadiusDisplay>(FindObjectsInactive.Include);
        inGameUI=InGameUI.instance;
    }

    void Update()
    {
        if (isPreviewing)
        {
            UpdatePreviewPosition();
            
            
            if (preView is TowerFan)
            {
                if (Mouse.current != null)
                {
                    
                    float scrollY = Mouse.current.scroll.ReadValue().y;

                    if (Mathf.Abs(scrollY) > 0.1f && Time.time >= lastScrollTime + scrollCooldown)
                    {
                        isRotating=true;
                        if (scrollY > 0f)
                        {
                            preView.transform.Rotate(0f, 90f, 0f); 
                        }
                        else if (scrollY < 0f)
                        {
                            preView.transform.Rotate(0f, -90f, 0f);
                        }
                        lastScrollTime = Time.time;

                        
                    }
                    
                    
                }
            }
        }
    }

    private void SetupPreview()
    {
        preView = Instantiate(prefab, transform);

        Renderer[] meshRenderers = preView.GetComponentsInChildren<Renderer>(true);
        foreach (var renderer in meshRenderers)
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = materialTransparent;
            }
            renderer.sharedMaterials = materials;
        }

        var colliders = preView.GetComponentsInChildren<Collider>(true);
        foreach (var col in colliders)
        {
            col.enabled = false;
        }
        
        preView.enabled = false; 
        preView.gameObject.SetActive(false);
    }

    private void UpdatePreviewPosition()
    {
        TileSlot tileSlot = editorManager.GetCurrentTile();
        
        if (tileSlot != null)
        {
            if (!preView.gameObject.activeSelf) preView.gameObject.SetActive(true);

            preView.transform.position = tileSlot.transform.position + offset;
            
            towerAttackRadiusDisplay.SetUp(preView.transform.position, preView.GetRange(), 32);
        }
        else
        {
            preView.gameObject.SetActive(false);
            towerAttackRadiusDisplay.setActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundManager.instance.PlayAudioHover();
        isPreviewing = true;
        if (preView is TowerFan) isRotating=true;
        // Reset góc xoay về mặc định mỗi khi lướt chuột vào thẻ bài mới
        preView.transform.rotation = Quaternion.identity;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPreviewing = false;
        preView.gameObject.SetActive(false);
        if (preView is TowerFan) isRotating=false;
        
        towerAttackRadiusDisplay.setActive(false); 
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SoundManager.instance.PlayAudioHover();
        if(inGameUI.GetReSource()<cost)
        {
            Debug.Log("You dont have enough money");
            Debug.Log("Soucr dont have money here");
            return;    
        }

        TileSlot tileSlot = editorManager.GetCurrentTile();
        
        if (preView is TowerFan) isRotating=false;
        if (tileSlot == null) 
        {
            return;
        }
        
       
        var tower = ObjectPoolingManager.instance.GetObject(ReturnTowerType(), tileSlot.transform.position);
        tower.transform.position = tileSlot.transform.position + offset;
        tower.transform.rotation = preView.transform.rotation;
        tower.transform.parent=tileSlot.transform;
        tileSlot.SetOccupied(true);

        towerAttackRadiusDisplay.setActive(false);
        
        isPreviewing = false;
        preView.gameObject.SetActive(false);

        inGameUI.SubReSource(cost);
        Debug.Log("Source money here");
        SoundManager.instance.PlayPlaceObject();
    }


    GameObject ReturnTowerType()
    {
        if(towerType.Equals(TowerType.CrowBow))  return ObjectPoolingManager.instance.prefabs[2];
        if(towerType.Equals(TowerType.Canon)) return ObjectPoolingManager.instance.prefabs[3];
        if(towerType.Equals(TowerType.Anti_Air_Harpoon)) return ObjectPoolingManager.instance.prefabs[4];
        if(towerType.Equals(TowerType.Anti_StealthUnitsFan)) return ObjectPoolingManager.instance.prefabs[5];  
        if(towerType.Equals(TowerType.HamerSmashing)) return ObjectPoolingManager.instance.prefabs[6];
        if(towerType.Equals(TowerType.MachineGun)) return ObjectPoolingManager.instance.prefabs[7];
        if(towerType.Equals(TowerType.SpiderNetTower)) return ObjectPoolingManager.instance.prefabs[8];

        return null; 
        
    }
}