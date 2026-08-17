using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class EnemyWaveDetail
{
    public Enemy enemyPrefab;
    public float timeBettweenWave;
    public int num; 
}

[Serializable]
public class EnemyWave
{
    public List<EnemyWaveDetail> enemyWaveDetails= new List<EnemyWaveDetail>();  
    public Transform tileSlotsParent;  
}




public class WaveManager : MonoBehaviour
{
    public List<EnemyWave> enemyWaveDetail= new List<EnemyWave>();
    public int currentWaveDetailIndex=0;    
    public List<PortalManager> portalManagers=new List<PortalManager>();

    
    public static WaveManager instance;
    public int idx=0;
    InGameUI inGameUI;
    void Awake()
    {
        if(instance==null)      
            instance=this;
        else
        {
            Destroy(gameObject);
        }

        inGameUI= FindFirstObjectByType<InGameUI>();

        currentWaveDetailIndex=0;
        idx=0;
        
       
    }

    public void StartWave() // mooix một lần spawn thêm 1 đợt tấn công enemy
    {
        if(portalManagers.Count==0)
            portalManagers.AddRange(FindObjectsByType<PortalManager>(FindObjectsSortMode.None));
            
        if (currentWaveDetailIndex < enemyWaveDetail.Count)
        {
            StartCoroutine(spawnEnemy());
        }


    }

    public void StartTileSlots()
    {
        Sequence s = DOTween.Sequence();
        
        
        if (currentWaveDetailIndex < enemyWaveDetail.Count && enemyWaveDetail[currentWaveDetailIndex].tileSlotsParent != null)
        {
            Transform _parent = enemyWaveDetail[currentWaveDetailIndex].tileSlotsParent;
            _parent.gameObject.SetActive(true);

            
            PortalManager[] newPortalsInWave = _parent.GetComponentsInChildren<PortalManager>();
            foreach (var p in newPortalsInWave)
            {
                if (!portalManagers.Contains(p))
                {
                   
                    p.transform.SetParent(portalManagers[0].transform.parent); 
                    portalManagers.Add(p);
                    EditorManager.instance.AddPortal(p);
                }
            }
           

            TileSlot[] newTiles = _parent.GetComponentsInChildren<TileSlot>();
            List<TileSlot> currents = EditorManager.instance.tileSlots;

            List<TileSlot> tileSlotToAdd = new List<TileSlot>();
            List<TileSlot> tileSlotToRemove = new List<TileSlot>();

            float delayTime = 0f;

            foreach (TileSlot newTile in newTiles)
            {
               
                TileSlot oldTile = currents.Find(t => 
                    Mathf.Abs(t.transform.position.x - newTile.transform.position.x) < 0.2f && 
                    Mathf.Abs(t.transform.position.z - newTile.transform.position.z) < 0.2f);

                if (oldTile != null && oldTile.tileID != newTile.tileID)
                {
                    Vector3 newTilePos = newTile.transform.localPosition;
                    newTile.transform.localPosition = new Vector3(newTilePos.x, -4f, newTilePos.z);
                    
                  
                    newTile.transform.SetParent(EditorManager.instance.transform);

                    s.Insert(delayTime, oldTile.transform.DOMoveY(-4f, 0.5f));
                    s.Insert(delayTime + 0.3f, newTile.transform.DOMoveY(0f, 0.5f));

                    tileSlotToAdd.Add(newTile);
                    tileSlotToRemove.Add(oldTile);

                    delayTime += 0.1f; 
                }
                else
                {
                    newTile.gameObject.SetActive(false); 
                }
            }

            foreach (var oldT in tileSlotToRemove)
            {
                currents.Remove(oldT);
                Destroy(oldT.gameObject, 3f);
            }
            foreach (var newT in tileSlotToAdd)
            {
                currents.Add(newT);
            }

            s.OnComplete(() =>
            {
                Debug.Log("Đã đổi gạch và thêm Portal xong! Tiến hành Spawn Enemy...");
                EditorManager.instance.BuildNavMesh(); 
              
            });
        }
    
       
    }
    

    IEnumerator spawnEnemy()
    {
        
                EnemyWave enemyWave=enemyWaveDetail[currentWaveDetailIndex];
            

                for(int i = 0; i < enemyWave.enemyWaveDetails.Count; i++)
                {
                    EnemyWaveDetail enemyWaveDetail= enemyWave.enemyWaveDetails[i];
                    for(int j = 0; j < enemyWaveDetail.num; j++)
                    {
                         Enemy e=portalManagers[idx].InstanceEnemy(portalManagers[idx].transform.position,
                                                        enemyWaveDetail.enemyPrefab,
                                                        portalManagers[idx].transform);
                                                        idx++;

                        if (idx == portalManagers.Count)  idx=0; //reset idx
                   
                
                        yield return new WaitForSeconds(enemyWaveDetail.timeBettweenWave);
                    }
                }
                
                currentWaveDetailIndex++;
               
            
    }

    public bool CheckEndOneRound()
    {
        for(int i=0;i<portalManagers.Count;i++)
        {
            if (portalManagers[i].GetRemainingEnemyCount() != 0)
            {
                    return false;
            }
        }

        if(currentWaveDetailIndex<enemyWaveDetail.Count)
        {
            inGameUI.SetisStartingFalse();
            inGameUI.StartingGameUI(); // khoiwr dondjg them game ui
        }
        else 
            {
                inGameUI.MoveUI_Up(1);
                Debug.Log("win");
                InGameUI.instance.StartVisibleWinGameCanvas();
            }
        return true;
    }

    public void ClearData()
    {
     
        if (enemyWaveDetail != null)
        {
            enemyWaveDetail.Clear();
        }

       
        currentWaveDetailIndex = 0; 
        idx = 0;

        
       

        portalManagers.Clear();
        Debug.Log("Đã dọn dẹp sạch sẽ dữ liệu Wave cũ!");
    }

    public void AddEnemyWave(EnemyWave e)
    {
        if(e==null)
            Debug.Log(null);
        enemyWaveDetail.Add(e);
    }
}

