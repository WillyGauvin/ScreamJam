using UnityEngine;

public class AnimationSpeedController : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator.speed = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
