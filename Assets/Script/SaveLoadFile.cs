using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
class TileData
{
    public int id;
    public float posX;
    public float posY;
    public float posZ;
    public float degreeY;
}

[Serializable]
class WaveEnemyData
{
    public int id;
    public int num;
    public float timeBettweenWave;
}

[Serializable]
class ListEnemyWave
{
    public List<WaveEnemyData> waveEnemies = new List<WaveEnemyData>();
    public List<TileData> dynamicTiles = new List<TileData>(); 
    public List<PortalData> dynamicPortals = new List<PortalData>();
}


[Serializable]
public class WavePointSF
{
    public Vector3 pos;
}

[Serializable]
class PortalData
{
    public int id;
    public Vector3 pos;
    public float yRot;
    public List<WavePointSF> wavePoints= new List<WavePointSF>();
}

[Serializable]
class CastlelData
{
    public Vector3 pos;
    public float yRot;
}

[Serializable]
class CardSelectSaveFile
{
    public string cardName;
    public bool isActive;
}



[Serializable]
class LevelData
{
    public List<TileData> tileDatas = new List<TileData>();  
    public List<ListEnemyWave> enemyDatas = new List<ListEnemyWave>();  
    public List<PortalData> portalDatas = new List<PortalData>();
    public List<CardSelectSaveFile> cardSelectsSF= new List<CardSelectSaveFile>();
    public float Resource; // tienef để mua tower
    public CastlelData castlelDatas;
}

public class SaveLoadFile: MonoBehaviour
{
    public static SaveLoadFile instance;
    public string NameFile = "Level_1";

    EditorManager editorManager;
    TileHolder tileHolder;
    WaveManager waveManager;
    PortalHolder portalHolder;
    CardSelector cardSelect;
    [SerializeField] Transform portalParent;
   
    public void SetNameFile(string name) => NameFile = name;

    void Awake()
    {
        if(instance == null)  instance = this;
        else Destroy(gameObject);
    }

    [ContextMenu("Save Map To JSON")]
    public void SaveFile()
    {
        if (editorManager == null) editorManager = GetComponent<EditorManager>();
        if (tileHolder == null) tileHolder = GetComponent<TileHolder>();
        if (portalHolder == null) portalHolder = GetComponent<PortalHolder>();
        if (waveManager == null) waveManager = FindAnyObjectByType<WaveManager>();
        if (cardSelect == null) cardSelect = FindAnyObjectByType<CardSelector>();

        LevelData levelData = new LevelData();

        List<TileSlot> tileSlots = editorManager.tileSlots;
        List<EnemyWave> enemyWaves = waveManager.enemyWaveDetail;

        // Lưu Portal
        List<PortalManager> portalManagers = new List<PortalManager>();
        portalManagers.AddRange(FindObjectsByType<PortalManager>(FindObjectsSortMode.None));
        SaveTileSlot(levelData, tileSlots);
        SaveEnemyWave(levelData, enemyWaves);
        SavePortals(levelData, portalManagers);
        SaveCards(levelData);
        SaveReSource(levelData);

        // BẢO VỆ MAIN HOUSE (Tránh NullReference)
        CastlelData castlelData = new CastlelData();
        MainHouse mainHouse = FindAnyObjectByType<MainHouse>();
        if (mainHouse != null)
        {
            castlelData.pos = mainHouse.transform.position;
            castlelData.yRot = mainHouse.transform.eulerAngles.y;
        }
        else
        {
            Debug.LogWarning("Không tìm thấy MainHouse trên Map! Bỏ qua lưu vị trí Castle.");
        }
        levelData.castlelDatas = castlelData;

        // Ghi File
        string folderPath = Application.persistentDataPath + "/Levels";
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string json = JsonUtility.ToJson(levelData, true);
        string filePath = folderPath + "/" + NameFile + ".json";
        File.WriteAllText(filePath, json);

        Debug.Log("<color=green>Lưu Map thành công vào: " + filePath + "</color>");
    }

    private static void SaveReSource(LevelData levelData)
    {
       
        if (InGameUI.instance != null)
        {
            levelData.Resource = InGameUI.instance.GetReSource();
        }
        else
        {
            
            InGameUI ui = FindAnyObjectByType<InGameUI>(FindObjectsInactive.Include);
            
            if (ui != null)
            {
                levelData.Resource = ui.resourceNum; 
                Debug.Log($"Đã lấy tài nguyên khởi điểm từ Editor: {levelData.Resource}");
            }
            else
            {
                Debug.LogWarning("Không tìm thấy InGameUI trên Scene. Gán tài nguyên mặc định = 0.");
                levelData.Resource = 0; 
            }
        }
    }

    private void SaveCards(LevelData levelData)
    {
        // lưu card inform
        foreach (var hit in cardSelect.cards)
        {
            CardSelectSaveFile cs = new CardSelectSaveFile();
            cs.isActive = hit.isEnabled;
            cs.cardName = hit.cardName;
            levelData.cardSelectsSF.Add(cs);
        }
    }

    private static void SavePortals(LevelData levelData, List<PortalManager> portalManagers)
    {
        foreach (var hit in portalManagers)
        {
            hit.AddWayPoint_SaveFile();
            PortalData portalData = new PortalData();
            portalData.id = hit.id;
            portalData.pos = hit.transform.position;
            portalData.yRot = hit.transform.eulerAngles.y;

            // duyet wavepoint
            foreach (var x in hit.GetListWayPoint())
            {
                WavePointSF wavePointSF = new WavePointSF();
                wavePointSF.pos = x.transform.position;
                portalData.wavePoints.Add(wavePointSF);
            }

            levelData.portalDatas.Add(portalData);
        }
    }

    private static void SaveEnemyWave(LevelData levelData, List<EnemyWave> enemyWaves)
    {
        foreach (var hit in enemyWaves)
        {
            ListEnemyWave listEnemyWave = new ListEnemyWave();
            
            foreach (var x in hit.enemyWaveDetails)
            {
                if (x.enemyPrefab == null) continue;
                WaveEnemyData w = new WaveEnemyData();
                w.id = x.enemyPrefab.id;
                w.num = x.num;
                w.timeBettweenWave = x.timeBettweenWave;
                listEnemyWave.waveEnemies.Add(w);
            }

            if (hit.tileSlotsParent != null)
            {
                
                TileSlot[] waveTiles = hit.tileSlotsParent.GetComponentsInChildren<TileSlot>(true);
                foreach (var t in waveTiles)
                {
                    TileData td = new TileData { id = t.tileID, posX = t.transform.position.x, 
                                                    posY = t.transform.position.y, 
                                                    posZ = t.transform.position.z, 
                                                    degreeY = t.transform.eulerAngles.y };
                    listEnemyWave.dynamicTiles.Add(td);
                }

         
                PortalManager[] wavePortals = hit.tileSlotsParent.GetComponentsInChildren<PortalManager>(true);
                foreach (var p in wavePortals)
                {
                    p.AddWayPoint_SaveFile();
                    PortalData pd = new PortalData { id = p.id, 
                                                    pos = p.transform.position, 
                                                        yRot = p.transform.eulerAngles.y };
                    foreach (var wp in p.GetListWayPoint())
                    {
                        WavePointSF wpf = new WavePointSF { pos = wp.transform.position };
                        pd.wavePoints.Add(wpf);
                    }
                    listEnemyWave.dynamicPortals.Add(pd);
                }
            }

            levelData.enemyDatas.Add(listEnemyWave);
        }
    }

    private static void SaveTileSlot(LevelData levelData, List<TileSlot> tileSlots)
    {
        foreach (var hit in tileSlots)
        {
            TileData tileData = new TileData();
            tileData.id = hit.tileID;
            tileData.posX = hit.transform.position.x;
            tileData.posY = hit.transform.position.y;
            tileData.posZ = hit.transform.position.z;
            tileData.degreeY = hit.transform.eulerAngles.y;
            levelData.tileDatas.Add(tileData);
        }
    }

    // Nút bấm trên Editor
    [ContextMenu("LoadFile")]
    public void LoadFileFromContextMenu()
    {
        LoadFile(NameFile);
    }

    // Hàm thực thi Load File
    public void LoadFile(string fileName)
    {
        if (editorManager == null) editorManager = GetComponent<EditorManager>();
        if (tileHolder == null) tileHolder = GetComponent<TileHolder>();
        if (portalHolder == null) portalHolder = GetComponent<PortalHolder>();
        if (cardSelect == null) cardSelect = FindAnyObjectByType<CardSelector>();
        if (waveManager == null) waveManager = FindAnyObjectByType<WaveManager>();

        EnemyHolder enemyHolder = GetComponent<EnemyHolder>();
        if (enemyHolder == null)
            enemyHolder = FindAnyObjectByType<EnemyHolder>();


        string folderPath = Application.persistentDataPath + "/Levels";
        if (!Directory.Exists(folderPath))
        {
            Debug.Log("Chưa có thư mục Levels");
            return;
        }

        string filePath = folderPath + "/" + fileName + ".json";
        Debug.Log(filePath);
        if (!File.Exists(filePath))
        {
            Debug.Log("Chưa có file " + fileName + ".json");
            return;
        }

        string json = File.ReadAllText(filePath);
        LevelData levelData = JsonUtility.FromJson<LevelData>(json);
        // ĐÃ SỬA: Kiểm tra xem data có lưu Castle không rồi mới đặt vị trí
        if (levelData.castlelDatas != null && editorManager != null)
        {
            editorManager.SetCastle(levelData.castlelDatas.pos, levelData.castlelDatas.yRot);
        }
        // Quy trình nạp Map
        editorManager.DesTroyTileSlot();
        LoadTileslot(levelData);
        LoadEnemy(enemyHolder, levelData);
        LoadPortal(levelData);

        LoadCardSelector(levelData);
        LoadReSource(levelData);
        Debug.Log("<color=cyan>Đã nạp Map thành công!</color>");
    }

    private static void LoadReSource(LevelData levelData)
    {
        InGameUI.instance.SetReSource(levelData.Resource);
    }

    private void LoadCardSelector(LevelData levelData)
    {
        foreach (var hit in levelData.cardSelectsSF)
        {
            foreach (var x in cardSelect.cards)
            {
                if (x.cardName == hit.cardName)
                {
                    x.isEnabled = hit.isActive;
                }
            }
        }
        cardSelect.ApplyCardSettings();
    }

    private void LoadPortal(LevelData levelData)
    {
        editorManager.ClearPortal();
        foreach (var hit in levelData.portalDatas)
        {
            PortalManager portalManager = Instantiate(GetPortalPrefabByID(hit.id, portalHolder),portalParent);
            portalManager.transform.position = hit.pos+Vector3.down*4f;
            portalManager.transform.rotation = Quaternion.Euler(0, hit.yRot, 0);
            portalManager.SetListWayPoints(hit.wavePoints);
            editorManager.AddPortal(portalManager);
        }
    }

    private void LoadEnemy(EnemyHolder enemyHolder, LevelData levelData)
    {
        if (waveManager != null) waveManager.ClearData();
        if (enemyHolder == null || levelData == null) return;

        for (int i = 0; i < levelData.enemyDatas.Count; i++)
        {
            var hit = levelData.enemyDatas[i];
            EnemyWave enemyWave = new EnemyWave();
            
            foreach (var x in hit.waveEnemies)
            {
                EnemyWaveDetail e = new EnemyWaveDetail();
                e.enemyPrefab = GetEnemyPrefabByID(x.id, enemyHolder);
                e.timeBettweenWave = x.timeBettweenWave;
                e.num = x.num;
                enemyWave.enemyWaveDetails.Add(e);
            }

            
            if (hit.dynamicTiles.Count > 0 || hit.dynamicPortals.Count > 0)
            {
                GameObject waveParent = new GameObject("Wave_" + i + "_Parent");
                waveParent.transform.SetParent(waveManager.transform);
                waveParent.SetActive(false);
                enemyWave.tileSlotsParent = waveParent.transform;

                foreach (var td in hit.dynamicTiles)
                {
                    GameObject tilePrefab = GetTilePrefabByID(td.id, tileHolder);
                    GameObject newTile = Instantiate(tilePrefab, 
                                            new Vector3(td.posX, td.posY, td.posZ), 
                                            Quaternion.Euler(0, td.degreeY, 0), 
                                            waveParent.transform);

                    TileSlot ts = newTile.GetComponent<TileSlot>();
                    if (ts == null) ts = newTile.AddComponent<TileSlot>();
                    ts.tileID = td.id;
                    ts.SetUp(editorManager);
                }

    
                foreach (var pd in hit.dynamicPortals)
                {
                    PortalManager portalPrefab = GetPortalPrefabByID(pd.id, portalHolder);
                    PortalManager newPortal = Instantiate(portalPrefab, pd.pos, 
                                                Quaternion.Euler(0, pd.yRot, 0), 
                                                        waveParent.transform);
                    newPortal.SetListWayPoints(pd.wavePoints);
                }
            }

            if (waveManager != null) waveManager.AddEnemyWave(enemyWave);
        }
    }

    private void LoadTileslot(LevelData levelData)
    {
        foreach (var hit in levelData.tileDatas)
        {
            GameObject visualPrefab = GetTilePrefabByID(hit.id, tileHolder);
            GameObject newTileObj = Instantiate(visualPrefab, editorManager.transform);
            TileSlot tileSlot = newTileObj.GetComponent<TileSlot>();
            if (tileSlot == null)
            {
                tileSlot = newTileObj.AddComponent<TileSlot>();
            }
            tileSlot.tileID = hit.id;
            tileSlot.transform.position = new Vector3(hit.posX, hit.posY, hit.posZ);
            tileSlot.transform.rotation = Quaternion.Euler(new Vector3(0, hit.degreeY, 0));

            tileSlot.SetUp(editorManager);
            editorManager.tileSlots.Add(tileSlot);
        }
        editorManager.MoveDown();
        editorManager.UpdateAnimationTileSlotsUp();


    }

    private GameObject GetTilePrefabByID(int id, TileHolder holder)
    {
        switch (id)
        {
            case 0: return holder.tileField;
            case 1: return holder.tileRoad;
            case 2: return holder.tile_sideway;
            case 3: return holder.tileHild_1;
            case 4: return holder.tileHild_2;
            case 5: return holder.tileHild_3;
            case 6: return holder.tile_bridge_field;
            case 7: return holder.tile_bridge_road;
            case 8: return holder.tile_bridge_sideway;
            case 9: return holder.tile_inner_corner;
            case 10: return holder.tile_inner_corner_small;
            case 11: return holder.tile_outer_corner;
            case 12: return holder.tile_outer_corner_small;
            case 99: return holder.tileField;
            default: return holder.tileField;
        }
    }

    private Enemy GetEnemyPrefabByID(int id, EnemyHolder holder)
    {
        if (holder == null)
        {
            Debug.LogWarning("null");
             return null;
        }
        
        switch (id)
        {
            case 0: return holder.enemyBasic;
            case 1: return holder.enemyFast;
            case 2: return holder.enemyHeavy;
            case 3: return holder.enemyStealth;
            case 4: return holder.enemySwarm;
            case 5: return holder.enemyFyling;
            case 6: return holder.enemyBoss;
            case 7: return holder.enemySpider;
            
            default: return null;
        }
    }

    private PortalManager GetPortalPrefabByID(int id, PortalHolder holder)
    {
        if (holder == null) return null;
        switch (id)
        {
            case 0: return holder.portalBasic;
            case 1: return holder.portalAdvance;
            default: return null;
        }
    }
}