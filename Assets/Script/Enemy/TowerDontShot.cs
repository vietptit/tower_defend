using UnityEngine;

public class TowerDontShot : MonoBehaviour
{
    [SerializeField] private float dontShotDuration = 3f;
    [SerializeField] float speed = 1f;
    
    Vector3 direction;

    void Start()
    {
        Destroy(gameObject, 4f);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tower"))
        {
            Debug.Log("TowerDontShot collided with Tower");
            Tower tower = other.GetComponent<Tower>();
            if (tower != null)
            {
                tower.SetCanShot(dontShotDuration);
            }
        }
    }
    
    public void SetUp(Vector3 dir)
    {
        direction = dir;
    }
    void Update()
    {
        if(direction == Vector3.zero)
        {
            return;
        }
        transform.forward=direction; 
        transform.position+=direction*Time.deltaTime*speed;
    }
}
