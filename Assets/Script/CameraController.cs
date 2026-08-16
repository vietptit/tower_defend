using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    // 1. DÙNG STATE MACHINE ĐỂ QUẢN LÝ LƯỒNG CHẠY RÕ RÀNG
    public enum CameraState
    {
        Orbiting,       // Chế độ di chuyển & xoay quanh Target
        Transitioning,  // Đang lướt giữa các góc máy (Khóa toàn bộ phím)
        Static          // Đứng im tại Menu hoặc Level Select
    }

    [Header("Trạng thái Camera")]
    [SerializeField] private CameraState currentState = CameraState.Orbiting;

    [Header("Mục tiêu xoay quanh (Empty Object làm tâm)")]
    [SerializeField] private Transform target; 
    
    [Header("Cài đặt tốc độ")]
    [SerializeField] float moveSpeed = 10f; 
    [SerializeField] float rotateSpeed = 0.5f; 

    [Header("Giới hạn Xoay (Lên/Xuống)")]
    [SerializeField] float minPitch = 10f; 
    [SerializeField] float maxPitch = 80f; 

    [Header("Giới hạn Không gian Di chuyển")]
    [SerializeField] Vector3 minBounds = new Vector3(-50f, 0f, -50f); 
    [SerializeField] Vector3 maxBounds = new Vector3(50f, 20f, 50f);

    [Header("Cài đặt Zoom")]
    [SerializeField] float distance = 15f;    
    [SerializeField] float minDistance = 4f;
    [SerializeField] float maxDistance = 20f;
    [SerializeField] float speedZoom = 15f;

    [Header("Góc máy tĩnh (Menu/Level)")]
    [SerializeField] private Vector3 camRotMainMenu;
    [SerializeField] private Vector3 camPositionMainMenu;
    [SerializeField] private Vector3 camRotLevelSelect;
    [SerializeField] private Vector3 camPositionLevelSelect;

    
    [Header("Thời gian lướt Camera")]
    public float transitionDuration = 1f;

    public static CameraController instance;

    // Biến nội bộ
    private float yaw = 0f;  
    private float pitch = 45f; 
    private Coroutine activeTransition;

    [SerializeField] VisualCard towerFanPreview; // để tránh trung lặp lăn chuột y

    void Awake()
    {
        instance=this;
        
    }


    void OnEnable()
    {
        MainMenuManager.SwitchChoseLevelScreen+=LevelCameraTransition;
        MainMenuManager.SwitchMenuState+=MenuCameraTransition;
        MainMenuManager.SwitchPlayScreen+=PLayCameraTransition;
    }

    void OnDisable()
    {
        MainMenuManager.SwitchChoseLevelScreen-=LevelCameraTransition;
         MainMenuManager.SwitchMenuState-=MenuCameraTransition;
         MainMenuManager.SwitchPlayScreen-=PLayCameraTransition;
    }
    void Start()
    {
        if (target == null) return;
        if(Test.instance!=null) return;
        
        SyncCameraWithEditor();
    }

    private void SyncCameraWithEditor()
    {
        
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;

        pitch = angles.x;
        if (pitch > 180f) pitch -= 360f;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0);
        distance = Vector3.Distance(transform.position, target.position);

        target.position = transform.position + (transform.forward * distance);
    }

    void Update()
    {
        if (currentState == CameraState.Transitioning) return;
    }

    void LateUpdate() 
    {
        
        if (currentState == CameraState.Orbiting && target != null)
        {
            HandleMovement();
            HandleRotation();
            HandleZoom();
            UpdateCameraTransform();
        }
    }

    private void HandleZoom()
    {
        
        if(towerFanPreview.isRotating) return;
        if (Mouse.current == null) return;
        float scrollY = Mouse.current.scroll.ReadValue().y;
        if (scrollY != 0)
        {
           
            distance -= Mathf.Sign(scrollY) * speedZoom * Time.deltaTime;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    private void HandleRotation()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            yaw += mouseDelta.x * rotateSpeed * Time.deltaTime;
            pitch -= mouseDelta.y * rotateSpeed * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null) return;

        float offsetX = 0;
        float offsetY = 0;

        if (Keyboard.current.wKey.isPressed) offsetY = 1;
        if (Keyboard.current.sKey.isPressed) offsetY = -1;
        if (Keyboard.current.aKey.isPressed) offsetX = -1;
        if (Keyboard.current.dKey.isPressed) offsetX = 1;

        if (offsetX != 0 || offsetY != 0)
        {
            Vector3 forwardDir = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 rightDir = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;

            Vector3 movement = (forwardDir * offsetY + rightDir * offsetX) * moveSpeed * Time.deltaTime;
            Vector3 newTargetPos = target.position + movement;

            newTargetPos.x = Mathf.Clamp(newTargetPos.x, minBounds.x, maxBounds.x);
            newTargetPos.y = Mathf.Clamp(newTargetPos.y, minBounds.y, maxBounds.y);
            newTargetPos.z = Mathf.Clamp(newTargetPos.z, minBounds.z, maxBounds.z);

            target.position = newTargetPos;
        }
    }

    private void UpdateCameraTransform()
    {
        transform.rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target.position - (transform.forward * distance);
    }

    // --- HỆ THỐNG CHUYỂN CẢNH --

    private void ChangeCameraState(Vector3 targetPos, Vector3 targetEuler, CameraState finalState)
    {
        if (activeTransition != null) StopCoroutine(activeTransition);
        activeTransition = StartCoroutine(TransitionRoutine(targetPos, targetEuler, finalState));
    }

    private IEnumerator TransitionRoutine(Vector3 targetPos, Vector3 targetEuler, CameraState finalState)
    {
        currentState = CameraState.Transitioning; // Khóa State Machine

        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        Quaternion endRot = Quaternion.Euler(targetEuler);

        float t = 0;
        while (t < transitionDuration)
        {
            t += Time.deltaTime;
            float percent = t / transitionDuration;

            
            float smoothPercent = Mathf.SmoothStep(0f, 1f, percent);

            transform.position = Vector3.Lerp(startPos, targetPos, smoothPercent);
            transform.rotation = Quaternion.Slerp(startRot, endRot, smoothPercent);
            
            yield return null;
        }

      
        transform.position = targetPos;
        transform.rotation = endRot;
        
        currentState = finalState; 
    }

    public void MenuCameraTransition() =>  ChangeCameraState(camPositionMainMenu, camRotMainMenu, CameraState.Static);
    public void LevelCameraTransition() => ChangeCameraState(camPositionLevelSelect, camRotLevelSelect, CameraState.Static);

    public void PLayCameraTransition() {
            Vector3 orbitRot = new Vector3(pitch, yaw, 0);
            Vector3 orbitPos = target.position - (Quaternion.Euler(orbitRot) * Vector3.forward * distance);
            ChangeCameraState(orbitPos, orbitRot, CameraState.Orbiting);
    }

    public void SetPanRotate(float SpeedPerScene)
    {
       
        float clampedPercent = Mathf.Clamp01(SpeedPerScene); 
        float targetRotateSpeed = Mathf.Lerp(0f, 100f, clampedPercent);
        rotateSpeed = targetRotateSpeed;
    }

    public void SetMoveSpeed(float speedPercent)
    {
        float clampedPercent = Mathf.Clamp01(speedPercent); 
        moveSpeed = Mathf.Lerp(0f, 100f, clampedPercent);
    }

    public void SetspeedZoom(float speedPercent)
    {
        float clampedPercent= Mathf.Clamp01(speedPercent);
        speedZoom=Mathf.Lerp(0,300f,speedPercent);
    }


}