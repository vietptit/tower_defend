using UnityEngine;

public class RotateAbit : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float rotationAngleThreadHolde = 10f;
    void Update()
    {
        float angle = Mathf.Sin(Time.time * rotationSpeed) * rotationAngleThreadHolde;
        transform.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}
