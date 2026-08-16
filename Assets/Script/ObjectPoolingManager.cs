using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolingManager : MonoBehaviour
{
    public List<GameObject> prefabs = new List<GameObject>();
    // 0 effect enemy die
    // 1 portalEffect enemyFly 
    // 2 tower CrowBow
    // 3 tower canon
    //4 Anti_Air_Harpoon
    // 5 Anti_StealthUnitsFan
    // 6 HamerSmashing
    // 7 MachineGun
    // 8 SpiderNetTower
    //9 canon's bullet
    //10 bullet's effect explore 
    //11 bot spiderprefab
    //12 audio shoot
    public static ObjectPoolingManager instance;
    
    private Dictionary<GameObject, ObjectPool<GameObject>> poolDictionary;
    
    [SerializeField] int defaultCapacity = 20;
    [SerializeField] int maxPoolSize = 200;

    void Awake()
    {
        
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return; 
        }

        
        InitizalizePools();
    }

    void InitizalizePools()
    {
        poolDictionary = new Dictionary<GameObject, ObjectPool<GameObject>>();
        foreach (var hit in prefabs)
        {
            CreateNewPool(hit);
        }
    }

    void CreateNewPool(GameObject prefab)
    {
        var pool = new ObjectPool<GameObject>(
            createFunc: () => NewPoolObject(prefab),
            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj => obj.SetActive(false),
            actionOnDestroy: obj => 
            {
        
                if (Application.isPlaying)
                {
                    Destroy(obj);
                }
                else
                {
                    DestroyImmediate(obj);
                }
            },
            collectionCheck: false,
            defaultCapacity: defaultCapacity,
            maxSize: maxPoolSize
        );

        poolDictionary.Add(prefab, pool);
        
       
        PreOnLoad(prefab, defaultCapacity);
    }

    private GameObject NewPoolObject(GameObject prefab)
    {
        GameObject newObject = Instantiate(prefab, transform);
        newObject.name = prefab.name;
        return newObject;
    }

    
    private void PreOnLoad(GameObject prefab, int num)
    {
        List<GameObject> tmp = new List<GameObject>(); 
        
       
        for(int i = 0; i < num; i++)
        {
            tmp.Add(poolDictionary[prefab].Get());
        }
        
      
        foreach(var hit in tmp)
        {
            poolDictionary[prefab].Release(hit);
        }
    }

    public GameObject GetObject(GameObject prefab,Vector3 position,Quaternion? rotation=null,Transform parent=null) 
    {
       
        if (!poolDictionary.ContainsKey(prefab))
        {
           
            CreateNewPool(prefab);
        }
        GameObject objectToGet= poolDictionary[prefab].Get();
        objectToGet.transform.position=position;
        objectToGet.transform.rotation=rotation??Quaternion.identity;
        objectToGet.transform.parent=parent;

        return objectToGet;

    }

    public void ReleaseGameobject(GameObject prefab, GameObject ObjectToRemove) 
    {
        if (poolDictionary.ContainsKey(prefab))
        {
            poolDictionary[prefab].Release(ObjectToRemove);
            
        }
    }
}