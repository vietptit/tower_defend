using System;
using System.Collections;
using System.Collections.Generic;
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

