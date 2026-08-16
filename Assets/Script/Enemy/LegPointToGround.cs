using UnityEngine;

public class LegPointToGround : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform myLeg;
    [SerializeField] private LayerMask groundLayer;
    public MoveSphere moveSphere; 

    [Header("Step Settings")]
    [SerializeField] private float baseDistanceThreshold = 0.3f;
    [SerializeField] private float baseStepSpeed = 10f; 
    [SerializeField] private float stepHeight = 0.3f; 

    [Header("Organic Feel")]
    [SerializeField] private float randomThresholdOffset = 0.05f; 
    [SerializeField] private float randomSpeedOffset = 2f;

    private Vector3 startPosition;
    private Vector3 currentTargetPos;
    public Vector3 LastPosition { get; private set; }

    private float stepProgress = 1f; 
    private float currentDistanceThreshold;
    private float currentStepSpeed;


    public bool IsMoving => stepProgress < 1f; 


    public bool WantsToStep 
    {
        get 
        {
            if (IsMoving) return false;
            return Vector3.Distance(LastPosition, moveSphere.GetPosition()) > currentDistanceThreshold;
        }
    }

    void Start()
    {
        LastPosition = transform.position;
        stepProgress = 1f;
        RandomizeStepParameters(); 
    }

    void Update()
    {
        PointToGround();

       
        if (IsMoving)
        {
            stepProgress += Time.deltaTime * currentStepSpeed;
            if (stepProgress > 1f) stepProgress = 1f;

            Vector3 currentPos = Vector3.Lerp(startPosition, currentTargetPos, stepProgress);
            currentPos.y += Mathf.Sin(stepProgress * Mathf.PI) * stepHeight;

            transform.position = currentPos;

            if (stepProgress >= 1f) 
            {
                LastPosition = currentTargetPos;
                RandomizeStepParameters();
            }
        }
        else
        {
            transform.position = LastPosition; 
        }
    }

    
    public void TakeStep()
    {
        stepProgress = 0f; 
        startPosition = LastPosition;
        currentTargetPos = moveSphere.GetPosition();
    }

    private void RandomizeStepParameters()
    {
        currentDistanceThreshold = baseDistanceThreshold + Random.Range(-randomThresholdOffset, randomThresholdOffset);
        currentStepSpeed = baseStepSpeed + Random.Range(-randomSpeedOffset, randomSpeedOffset);
    }

    private void PointToGround()
    {
        if (Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f, groundLayer))
        {
            target.position = hit.point;
            Vector3 forwardDirection = (hit.point - transform.position).normalized;
            
            if (forwardDirection != Vector3.zero)
            {
                myLeg.forward = forwardDirection;
                myLeg.Rotate(0, 0, 180f, Space.Self);
            }
        }
    }
}