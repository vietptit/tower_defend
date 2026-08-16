using UnityEngine;

public class RotateAxis : MonoBehaviour
{
    [SerializeField] Vector3 Axis;
    [SerializeField] float speed=5f;
    

    // Update is called once per frame
    void Update()
    {
        
        transform.Rotate(Axis,speed*Time.deltaTime);
    }
}
