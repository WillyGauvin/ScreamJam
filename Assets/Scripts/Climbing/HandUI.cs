using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HandController))]
[RequireComponent(typeof(StaminaComponent))]
public class HandUI : MonoBehaviour
{
    private StaminaComponent staminaComp;
    private HandGrabComponent handGrabComp;

    private SpriteRenderer spriteRenderer;
    private Material mat;

    [SerializeField] Sprite handOpen, handClosed;

    private float fillAmount = 0.0f;

    Tween shakeTween;

    private void Awake()
    {
        staminaComp = GetComponent<StaminaComponent>();
        handGrabComp = GetComponent<HandGrabComponent>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        mat = spriteRenderer.material;
    }
    private void OnEnable()
    {
        handGrabComp.BeganHold += SetImageToClosed;
        handGrabComp.ReleasedHold += SetImageToOpen;
    }

    private void OnDisable()
    {
        handGrabComp.BeganHold -= SetImageToClosed;
        handGrabComp.ReleasedHold -= SetImageToOpen;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        SetFill();

        if (fillAmount > 0.5f && handGrabComp.HasHold())
        {
            if (!shakeTween.IsActive())
            {
                //shakeTween = handRectTransform.DOShakeAnchorPos(5.0f, 0.01f, 15, 90, false, false).SetSpeedBased();
                shakeTween = transform.DOShakePosition(5.0f, 0.05f, 15, 90, false, false).SetSpeedBased();
            }
        }
        else
        {
            shakeTween.Kill();
        }
    }

    private void SetImageToClosed()
    {
        spriteRenderer.sprite = handClosed;
    }

    private void SetImageToOpen()
    {
        spriteRenderer.sprite = handOpen;
    }

    private void SetFill()
    {
        fillAmount = 1 - (staminaComp.stamina / staminaComp.maxStamina);
        mat.SetFloat("_FillAmount", fillAmount);
    }
}
