using TMPro;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TileSlot)), CanEditMultipleObjects]
public class TileSlotEditor : Editor
{
    GUIStyle centeredStyle;
    static string levelNameInput = "Level 1";

    public override void OnInspectorGUI()
    {
        float buttonWidth = (EditorGUIUtility.currentViewWidth - 25) / 2;
        float buttonWidthBut1div3 = (EditorGUIUtility.currentViewWidth - 25) / 3;

        centeredStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            fontSize = 16
        };

        serializedObject.Update();
        base.OnInspectorGUI();

        // [TỐI ƯU 1] Tìm TileHolder 1 lần duy nhất thay vì tìm mỗi khi bấm nút
        TileHolder holderRef = FindFirstObjectByType<TileHolder>();
        if (holderRef == null)
        {
            EditorGUILayout.HelpBox("Không tìm thấy GameObject chứa script TileHolder trong Scene!", MessageType.Warning);
            return;
        }

        GUILayout.Label("Tile Option", centeredStyle);
        
        if (GUILayout.Button("tile_sideway", GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_sideway, 2); // Sideway ID = 2

        GUILAYOUT_TILEFILED_AND_TILEROAD(buttonWidth, holderRef);
        GUILAYOUT_TILEHILL(buttonWidthBut1div3, holderRef);
        GUILAYOUT_TILE_BRIDGE(buttonWidthBut1div3, holderRef);
        GUILAYOUT_TILE_INNER_CORNER(buttonWidth, holderRef);
        GUILAYOUT_TILE_OUTTER_CORNER(buttonWidth, holderRef);

        GUILayout.Space(10);
        GUILayout.Label("Tile Controller", centeredStyle);
        
        // Rotate
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("RotateRight_90_deg", GUILayout.Width(buttonWidth)))
            RotateSelectedTiles(false);
            
        if (GUILayout.Button("RotateLeft_90_deg", GUILayout.Width(buttonWidth)))
            RotateSelectedTiles(true);
        GUILayout.EndHorizontal();

        // Move yOffset
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Move_yOffset_Up", GUILayout.Width(buttonWidth)))
            MoveSelectedTilesOffset(0.1f);
            
        if (GUILayout.Button("Move_yOffset_Down", GUILayout.Width(buttonWidth)))
            MoveSelectedTilesOffset(-0.1f);
        GUILayout.EndHorizontal();

        GUILayout.Space(10);
        GUILayout.Label("Level Setup", centeredStyle);
        GUILAYOUT_TileLevel(holderRef);
    }

    // =========================================================================
    // CÁC HÀM HELPER ĐỂ TỐI ƯU (Tránh lặp lại code)
    // =========================================================================

    // [TỐI ƯU 2] Gom toàn bộ logic vòng lặp đổi Tile vào 1 hàm duy nhất
   private void ApplyTileChange(GameObject tileHolderPrefab, int newTileID)
    {
        if (tileHolderPrefab == null) return;

        foreach (var obj in targets)
        {
            TileSlot t = (TileSlot)obj;
            
            // [SỬA Ở ĐÂY] Phải truyền chữ 't' (Script) thay vì 't.gameObject'
            Undo.RecordObject(t, "Change Tile Type"); 
            
            t.SwitchTile(tileHolderPrefab);
            t.tileID = newTileID; // Gán ID cho hệ thống ma trận
            
            // [SỬA Ở ĐÂY] Đánh dấu Script đã bị thay đổi để Unity Lưu lại khi bấm Ctrl + S
            EditorUtility.SetDirty(t); 
        }
    }

    private void RotateSelectedTiles(bool rotateLeft)
    {
        foreach (var obj in targets)
        {
            TileSlot t = (TileSlot)obj;
            Undo.RecordObject(t.transform, "Rotate Tile");
            t.RotateTile(rotateLeft);
            EditorUtility.SetDirty(t);
        }
    }

    private void MoveSelectedTilesOffset(float offset)
    {
        foreach (var obj in targets)
        {
            TileSlot t = (TileSlot)obj;
            Undo.RecordObject(t.transform, "Move Tile Offset");
            t.MoveOffsetUP(offset);
            EditorUtility.SetDirty(t);
        }
    }

    // =========================================================================
    // CÁC HÀM VẼ NÚT BẤM GIAO DIỆN
    // =========================================================================

    private void GUILAYOUT_TILEFILED_AND_TILEROAD(float buttonWidth, TileHolder holderRef)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Field", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tileField, 0); // Field ID = 0
            
        if (GUILayout.Button("Road", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tileRoad, 1);  // Road ID = 1
        GUILayout.EndHorizontal();
    }

    private void GUILAYOUT_TILEHILL(float buttonWidthBut1div3, TileHolder holderRef)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("tile_hill_1", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tileHild_1, 3);
            
        if (GUILayout.Button("tile_hill_2", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tileHild_2, 4);
            
        if (GUILayout.Button("tile_hill_3", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tileHild_3, 5);
        GUILayout.EndHorizontal();
    }

    private void GUILAYOUT_TILE_BRIDGE(float buttonWidthBut1div3, TileHolder holderRef)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("tile_bridge_field", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_bridge_field, 6);
            
        if (GUILayout.Button("tile_bridge_road", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_bridge_road, 7);
            
        if (GUILayout.Button("tile_bridge_sideway", GUILayout.Width(buttonWidthBut1div3), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_bridge_sideway, 8);
        GUILayout.EndHorizontal();
    }

    private void GUILAYOUT_TILE_INNER_CORNER(float buttonWidth, TileHolder holderRef)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("tile_inner_corner", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_inner_corner, 9);
            
        if (GUILayout.Button("tile_inner_corner_small", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_inner_corner_small, 10);
        GUILayout.EndHorizontal();
    }

    private void GUILAYOUT_TILE_OUTTER_CORNER(float buttonWidth, TileHolder holderRef)
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("tile_outer_corner", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_outer_corner, 11);
            
        if (GUILayout.Button("tile_outer_corner_small", GUILayout.Width(buttonWidth), GUILayout.Height(40)))
            ApplyTileChange(holderRef.tile_outer_corner_small, 12);
        GUILayout.EndHorizontal();
    }

    private void GUILAYOUT_TileLevel(TileHolder holderRef)
    {
        levelNameInput = EditorGUILayout.TextField("Level Name:", levelNameInput);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Set As Level", GUILayout.Height(40)))
        {
            foreach (var obj in targets)
            {
                TileSlot tileSlot = (TileSlot)obj;

                // Quy định ô Text Level mang ID 99
                tileSlot.SwitchTile(holderRef.tileField);
                tileSlot.tileID = 99; 

                // Xóa text cũ nếu có (Dùng Undo để có thể Ctrl Z)
                Transform oldText = tileSlot.transform.Find("LevelTextLabel");
                if (oldText != null)
                {
                    Undo.DestroyObjectImmediate(oldText.gameObject);
                }

                // Tạo text mới
                GameObject textObj = new GameObject("LevelTextLabel");
                Undo.RegisterCreatedObjectUndo(textObj, "Create Level Text");
                textObj.transform.SetParent(tileSlot.transform);

                textObj.transform.localPosition = new Vector3(0, .7f, 0);
                textObj.transform.localRotation = Quaternion.Euler(90, 0, 90);

                TextMeshPro tmp = Undo.AddComponent<TextMeshPro>(textObj);
                tmp.text = levelNameInput;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.fontStyle = FontStyles.Bold;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 0f;
                tmp.fontSizeMax = 8f;

                LevelController levelCtrl = tileSlot.gameObject.GetComponent<LevelController>();
                if (levelCtrl == null)
                {
                    levelCtrl = Undo.AddComponent<LevelController>(tileSlot.gameObject);
                }

                RectTransform rectTransform = textObj.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(0.8f, 0.8f);

                EditorUtility.SetDirty(tileSlot.gameObject);
            }
        }
        GUILayout.EndHorizontal();
    }
}