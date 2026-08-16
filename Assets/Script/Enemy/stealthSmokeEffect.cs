using UnityEngine;
using System.Collections.Generic;

public class StealthSmokeEffect : MonoBehaviour
{
    private int enemyLayer;
    
    // Tạo một danh sách để nhớ mặt những con quái đang ở trong khói
    private List<Enemy> enemiesInside = new List<Enemy>();
    [SerializeField] Material transparentMaterial;

    void Start()
    {
        enemyLayer = LayerMask.NameToLayer("Enemy");
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == enemyLayer)
        {
            if (other.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.SetStealth(true,transparentMaterial);
                // Thêm quái vào danh sách quản lý
                if (!enemiesInside.Contains(enemy))
                {
                    enemiesInside.Add(enemy);
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
         if (other.gameObject.layer == enemyLayer)
        {
            if (other.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.SetStealth(false,transparentMaterial);
                // Xóa quái khỏi danh sách khi nó tự đi ra ngoài
                enemiesInside.Remove(enemy);
            }
        }
    }

    void OnEnable()
    {
        Enemy enemy=transform.parent.GetComponent<Enemy>();
        enemiesInside.Add(enemy);
        enemy.SetStealth(true,transparentMaterial);
    }
    // Hàm này tự động chạy ngay trước khi cục khói bị Destroy hoặc SetActive(false)
    void OnDisable()
    {
        // Giải trừ tàng hình cho TẤT CẢ quái vật còn kẹt lại trong danh sách
        foreach (Enemy enemy in enemiesInside)
        {
            // Kiểm tra != null đề phòng trường hợp con quái đã bị tháp bắn chết trước đó
            if (enemy != null)
            {
                enemy.SetStealth(false,transparentMaterial);
            }
        }
        
        // Dọn dẹp danh sách
        enemiesInside.Clear();
    }
}