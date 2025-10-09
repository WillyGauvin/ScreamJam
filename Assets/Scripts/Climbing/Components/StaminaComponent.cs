using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HandController))]
public class StaminaComponent : MonoBehaviour
{
    private HandController hand;

    public float stamina = 0.0f;

    public float maxStamina = 100.0f;

    [SerializeField] float regenRate = 33.0f;

    [SerializeField] float regenWaitTime = 1.0f;

    [SerializeField] float staminaDecayRate = 20.0f;

    private float decayMultiplier = 0.0f;

    private bool isRegening = false;

    private void Awake()
    {
        hand = GetComponent<HandController>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stamina = maxStamina;
    }

    // Update is called once per frame
    void Update()
    {
        decayMultiplier = 0.0f;
        if (hand.HasHold()) decayMultiplier += 1.0f;

        if (decayMultiplier > 0.0f)
        {
            if (isRegening)
            {
                StopAllCoroutines();
                isRegening = false;
            }

            stamina = Mathf.Max(stamina - staminaDecayRate * decayMultiplier * Time.deltaTime, 0.0f);

            if (stamina <= 0.0f)
            {
                hand.Release();
            }
        }
        else
        {
            if (!isRegening)
            {
                StartCoroutine(Regenerate());
            }
        }
    }

    IEnumerator Regenerate()
    {
        isRegening = true;
        yield return new WaitForSeconds(regenWaitTime);

        while (stamina < maxStamina)
        {
            stamina = Mathf.Min(stamina + regenRate * Time.deltaTime, maxStamina);
            yield return null;
        }

        isRegening = false;
    }
}
