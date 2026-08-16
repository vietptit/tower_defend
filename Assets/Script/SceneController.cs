using UnityEngine;
using UnityEngine.SceneManagement;
using System; // Cần thiết nếu bạn dùng Action

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    void Awake()
    {
        if(instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Đã sửa hàm này
    public void LoadLevel(string newLevelNext) 
    {
      SaveLoadFile.instance.LoadFile(newLevelNext);
        
    }
 
    

    
    
}