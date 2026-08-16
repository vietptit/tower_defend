using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Test))] 
[CanEditMultipleObjects] 
public class PracticeController : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        base.OnInspectorGUI(); 

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Start", GUILayout.Height(40)))
        {
            if (!EditorApplication.isPlaying)
            {
                EditorApplication.isPlaying = true;
                
            }
            else
            {
                Debug.Log("Game đang chạy rồi!");
            }
        }
        GUILayout.EndHorizontal();
        
        serializedObject.ApplyModifiedProperties();
    }
}