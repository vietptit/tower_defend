using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    [SerializeField] private float lifeTime = 1.5f;
    [HideInInspector] public GameObject originalPrefab; 

    private void OnEnable()
    {
       
        Invoke(nameof(ReturnToPool), lifeTime);
    }

    private void OnDisable()
    {
        
        CancelInvoke(nameof(ReturnToPool)); 
    }

    private void ReturnToPool()
    {
       
        if (originalPrefab != null)
        {
            ObjectPoolingManager.instance.ReleaseGameobject(originalPrefab, gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}