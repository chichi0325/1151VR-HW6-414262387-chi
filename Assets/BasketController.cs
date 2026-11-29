using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BasketController : MonoBehaviour
{
    [Header("九宮格範圍")]
    public float minX = -2f;
    public float maxX = 2f;
    public float minZ = -2f;
    public float maxZ = 2f;
    public float basketY = 0.5f;
    public float moveSpeed = 18f;

    [Header("移動模式")]
    public bool snapToGrid = true;
    public float gridStep = 2f;
    public Camera targetCamera;

    [Header("導演參考（可留空自動尋找）")]
    public GameDirector director;

    private Vector3 targetPosition;

    private void Awake()
    {
        EnsureReferences();
        ResetBasketPosition();
    }

    private void OnEnable()
    {
        EnsureReferences();
        targetPosition = transform.position;
        targetPosition.y = basketY;
    }

    private void EnsureReferences()
    {
        if (director == null)
        {
            director = FindAnyObjectByType<GameDirector>();
        }
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    public void ResetBasketPosition()
    {
        targetPosition = new Vector3(0f, basketY, 0f);
        transform.position = targetPosition;
    }

    private void Update()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }

        HandleMouseClickMove();
        HandleKeyboardMove();

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);
        targetPosition.y = basketY;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    private void HandleMouseClickMove()
    {
        bool clicked = false;
        Vector2 screenPos = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
            screenPos = Mouse.current.position.ReadValue();
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!clicked && Input.GetMouseButtonDown(0))
        {
            clicked = true;
            screenPos = Input.mousePosition;
        }
#endif

        if (!clicked) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("[Basket] 被 EventSystem 擋住（可能點到 UI 或有透明 UI 蓋住）");
            return;
        }

        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[Basket] 找不到 Camera（Target Camera 與 Camera.main 皆為空）");
            return;
        }

        Ray ray = cam.ScreenPointToRay(screenPos);
        Plane movePlane = new Plane(Vector3.up, new Vector3(0f, basketY, 0f));

        if (movePlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            if (snapToGrid && gridStep > 0.01f)
            {
                hitPoint.x = Mathf.Round(hitPoint.x / gridStep) * gridStep;
                hitPoint.z = Mathf.Round(hitPoint.z / gridStep) * gridStep;
            }
            targetPosition = new Vector3(hitPoint.x, basketY, hitPoint.z);
            Debug.Log($"[Basket] 點擊目標位置: {targetPosition}");
        }
        else
        {
            Debug.LogWarning("[Basket] 射線未打到移動平面，請檢查 Main Camera 朝向與 Basket Y");
        }
    }

    private void HandleKeyboardMove()
    {
        float stepX = 0f;
        float stepZ = 0f;
        float holdX = 0f;
        float holdZ = 0f;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) stepX -= 1f;
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) stepX += 1f;
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) stepZ -= 1f;
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) stepZ += 1f;

            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) holdX -= 1f;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) holdX += 1f;
            if (kb.downArrowKey.isPressed || kb.sKey.isPressed) holdZ -= 1f;
            if (kb.upArrowKey.isPressed || kb.wKey.isPressed) holdZ += 1f;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) stepX -= 1f;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) stepX += 1f;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) stepZ -= 1f;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) stepZ += 1f;

        holdX = Input.GetAxisRaw("Horizontal");
        holdZ = Input.GetAxisRaw("Vertical");
#endif

        if (snapToGrid)
        {
            if (stepX != 0f)
            {
                targetPosition.x += Mathf.Sign(stepX) * gridStep;
                Debug.Log($"[Basket] 鍵盤水平移動 -> targetX: {targetPosition.x}");
            }
            if (stepZ != 0f)
            {
                targetPosition.z += Mathf.Sign(stepZ) * gridStep;
                Debug.Log($"[Basket] 鍵盤垂直移動 -> targetZ: {targetPosition.z}");
            }
        }
        else
        {
            targetPosition.x += holdX * moveSpeed * Time.deltaTime;
            targetPosition.z += holdZ * moveSpeed * Time.deltaTime;
        }
    }
}