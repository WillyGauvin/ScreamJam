using UnityEngine;
using UnityEngine.UI;

public class WorldOverlayImage : MonoBehaviour
{
    [Header("Target")]
    public Transform worldTarget; // The 3D object to track

    [Header("Scaling")]
    [Tooltip("Scale at reference distance (1 = normal size at reference distance).")]
    public float baseScale = 1f;
    [Tooltip("Distance at which the image is full size.")]
    public float referenceDistance = 5f;
    [Tooltip("Minimum scale multiplier (prevents shrinking to 0).")]
    public float minScale = 0.2f;
    [Tooltip("Maximum scale multiplier (prevents becoming huge).")]
    public float maxScale = 1f;

    [Header("Smoothing")]
    public float moveSmoothSpeed = 15f;   // How fast the UI moves
    public float scaleSmoothSpeed = 10f;  // How fast the scale changes

    [Header("References")]
    [SerializeField] Camera mainCamera;
    [SerializeField] Canvas canvas;

    private RectTransform rectTransform;

    [SerializeField] bool debug;

    private Vector2 targetCanvasPos;
    private float targetScale;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if (worldTarget == null) return;

        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldTarget.position);

        if (screenPos.z <= 0f)
        {
            screenPos.z = 0.1f;
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform, // Canvas RectTransform
            screenPos,                         // Screen space position
            canvas.renderMode == RenderMode.ScreenSpaceCamera ? mainCamera : null,
            out targetCanvasPos
        );


        // Smoothly move
        rectTransform.localPosition = Vector2.Lerp(
            rectTransform.localPosition,
            targetCanvasPos,
            Time.deltaTime * moveSmoothSpeed
        ); ;


        float scale = baseScale * (referenceDistance / screenPos.z);
        scale = Mathf.Clamp(scale, minScale, maxScale);

        // Smoothly scale
        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            Vector3.one * scale,
            Time.deltaTime * scaleSmoothSpeed
        );
    }
}
