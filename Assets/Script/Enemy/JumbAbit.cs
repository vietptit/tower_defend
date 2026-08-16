using UnityEngine;

public class JumbAbit : MonoBehaviour
{
    float heightDefault;
    [SerializeField] private float jumpHeight = 0.1f;
    [SerializeField] private float jumpSpeed = 2f;
    [SerializeField] ParticleSystem jumpEffect;

    private float previousY;
    private bool wasGoingDown;

    void Start()
    {
        heightDefault = transform.position.y;
        previousY = heightDefault; 
    }

    void Update()
    {
        
        float newY = heightDefault + Mathf.Sin(Time.time * jumpSpeed) * jumpHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        bool isGoingDown = newY < previousY;


        if (wasGoingDown && !isGoingDown)
        {
            if (jumpEffect != null && !jumpEffect.isPlaying)
            {
                jumpEffect.Play();
               
            }
        }

      
        wasGoingDown = isGoingDown;
        previousY = newY;
    }
}