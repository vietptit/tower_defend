using System;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


public class LevelController : MonoBehaviour, IPointerDownHandler
{
    TextMeshPro textMeshPro;
    SceneController sceneController;
    public static event Action<string> SwitchLevel;
    void Start()
    {
        textMeshPro=GetComponentInChildren<TextMeshPro>();
        sceneController=SceneController.instance;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        SwitchLevel?.Invoke(textMeshPro.text);
        
        SoundManager.instance.PLayAudioFight();
                
        
    }

   

    
}
