using UnityEngine;

public class VisualPortalController : MonoBehaviour
{
    void OnEnable()
    {
        Invoke(nameof(DisAppearAfter1Second),1f);
    }

    void DisAppearAfter1Second()
    {
        ObjectPoolingManager.instance.ReleaseGameobject(ObjectPoolingManager.instance.prefabs[1],gameObject);
    }
}
