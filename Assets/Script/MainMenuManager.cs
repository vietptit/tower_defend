using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public enum TypeMenu
{
    PLAY,
    Menu,
    SETTING,
    CREDIT,
    QUIT,
    Level,
    Pause,
    None
}

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] List<MainMenuPresenter> listButtons= new List<MainMenuPresenter>();
   
    public TypeMenu typeMenu;
    public static event Action SwitchMenuState;
    public static event Action SwitchChoseLevelScreen;
    public static event Action SwitchPlayScreen;
    public static MainMenuManager instance;
    [SerializeField] CanvasGroup SwithScene;
    [SerializeField] MainMenuPresenter PauseCavnas;

    bool isLoadingScene;

    void OnEnable()
    {
        SwitchMenuState+=()=> SwitchState(TypeMenu.Menu);
        SwitchMenuState+=SetActiveMainMenuUI;
        LevelController.SwitchLevel+=(string tmp)=>PlayButton();

    }

    void OnDisable()
    {
         SwitchMenuState-=()=> SwitchState(TypeMenu.Menu);
         SwitchMenuState-=SetActiveMainMenuUI;
         LevelController.SwitchLevel-=(string tmp)=>PlayButton();
    }

    void Awake()
    {
        listButtons.AddRange(GetComponentsInChildren<MainMenuPresenter>(true));
        
        if(instance==null)
            instance=this;
        else
            Destroy(gameObject);

    }



    void Start()
    {
        if(Test.instance==null)
            SwitchMenuState?.Invoke();
        
        if (SwithScene != null)
        {
            StartCoroutine(FadeIn());
        }
    }

    public void ChoseLevelButton() // ddax gan o button
    {
        disableViewMainMenu();
        SwitchState(TypeMenu.Level);
        SwitchChoseLevelScreen.Invoke();  
    }

    public void QuitButton()
    {
        if(EditorApplication.isPlaying)
            EditorApplication.isPlaying=false;
        else
            Application.Quit();
        
    }

    public void Credit(MainMenuPresenter x)
    {
        disableViewMainMenu(x);
    }


    public void Setting(MainMenuPresenter x)
    {
        disableViewMainMenu(x);
    }

    public void disableViewMainMenu(MainMenuPresenter x=null, bool isMainMenu=false)
    {
        if(isMainMenu==false)
            mainMenu.SetActive(false);
        else
        {
            if (!mainMenu.activeSelf)
            {

                mainMenu.SetActive(true);
            }
            else
            {
                mainMenu.SetActive(false);
            }
        }

        foreach(var hit in listButtons)
        {
            hit.gameObject.SetActive(false);
        }
        if(x!=null)
            x.gameObject.SetActive(true);
    }

    public void PlayButton()
    {
        
        SwitchState(TypeMenu.PLAY);
        SwitchPlayScreen?.Invoke();
    }
        


    public void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            SetActiveMainMenuUI();
            
        }   
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.timeScale > 0)
            {
                
                Time.timeScale = 0;
                disableViewMainMenu(PauseCavnas); // Hiện menu pause
            }
            else
            {
                ContinueGame();
            }
        }
    }

    public void ContinueGame()
    {
        Time.timeScale = 1;
        disableViewMainMenu(null); // Ẩn hết menu
    }

    public void ReloadScene()=> StartCoroutine(FadeOutAndLoad()); // gan o button tro ve menu roi

    

    public IEnumerator FadeOutAndLoad()
    {
        Time.timeScale = 1;
        isLoadingScene = true;

        SwithScene.gameObject.SetActive(true);
        SwithScene.blocksRaycasts = true;

       
        float fadeDuration = 0.5f;
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            SwithScene.alpha = Mathf.Lerp(0, 1, time / fadeDuration);
            yield return null;
        }
        SwithScene.alpha = 1;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        asyncLoad.allowSceneActivation = false;
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }
        asyncLoad.allowSceneActivation = true; 
    }

    public IEnumerator FadeIn()
    {
        
        SwithScene.gameObject.SetActive(true);
        SwithScene.alpha = 1;
        SwithScene.blocksRaycasts = true;

       
        float fadeDuration = 0.5f;
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            SwithScene.alpha = Mathf.Lerp(1, 0, time / fadeDuration);
            yield return null;
        }
        
        SwithScene.alpha = 0;
        SwithScene.blocksRaycasts = false; 
    }

    
    public void SetActiveMainMenuUI()
    {
        disableViewMainMenu(null,true);
        
    }

    void SwitchState(TypeMenu typeMenu)
    {
        this.typeMenu=typeMenu;
    }

    
}
