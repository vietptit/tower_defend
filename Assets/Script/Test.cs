using UnityEngine;

public class Test : MonoBehaviour
{
    MainMenuManager mainMenuManager;
    public static Test instance;

    void Awake()
    {
        if(instance==null)
            instance=this;
        else
            Destroy(gameObject);
    }
    void Start()
    {
        // Khi game vừa chạy lên, Unity sẽ tự động gọi hàm này
        PlayGame(); 
    }

    public void PlayGame()
    {
        Debug.Log("playGame");
        EditorManager editorManager= FindAnyObjectByType<EditorManager>();
        mainMenuManager=FindAnyObjectByType<MainMenuManager>();
        
        editorManager.BuildNavMesh();
        mainMenuManager.PlayButton();
    }
}
