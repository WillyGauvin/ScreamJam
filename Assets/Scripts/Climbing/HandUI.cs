using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HandController))]
[RequireComponent(typeof(StaminaComponent))]
public class HandUI : MonoBehaviour
{
    private StaminaComponent staminaComp;
    private HandController handController;

    [SerializeField] Sprite handOpen, handClosed;

    [SerializeField] RectTransform handRectTransform;
    [SerializeField] Image hand, fillhand;

    private float fillAmount = 0.0f;

    Tween shakeTween;

    private void Awake()
    {
        staminaComp = GetComponent<StaminaComponent>();
        handController = GetComponent<HandController>();
    }
    private void OnEnable()
    {
        handController.BeganHold += SetImageToClosed;
        handController.ReleasedHold += SetImageToOpen;
    }

    private void OnDisable()
    {
        handController.BeganHold -= SetImageToClosed;
        handController.ReleasedHold -= SetImageToOpen;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fillhand.fillAmount = 0.0f;
        fillhand.sprite = handOpen;
        hand.sprite = handOpen;
    }

    // Update is called once per frame
    void Update()
    {
        fillAmount = 1 - (staminaComp.stamina / staminaComp.maxStamina);

        fillhand.fillAmount = fillAmount;
        //Some other logic for when we are getting close to running out

        if (fillAmount > 0.5f && handController.HasHold())
        {
            if (!shakeTween.IsActive())
            {
                shakeTween = handRectTransform.DOShakeAnchorPos(5.0f, 0.01f, 15, 90, false, false).SetSpeedBased();
            }
        }
        else
        {
            shakeTween.Kill();
        }
    }

    private void SetImageToClosed()
    {
        fillhand.sprite = handClosed;
        hand.sprite = handClosed;
    }

    private void SetImageToOpen()
    {
        fillhand.sprite = handOpen;
        hand.sprite = handOpen;
    }
}
