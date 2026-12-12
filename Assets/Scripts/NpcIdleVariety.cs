using UnityEngine;

public class NpcIdleVariety : MonoBehaviour
{
    [SerializeField] private float minDelay = 4f;
    [SerializeField] private float maxDelay = 9f;

    private Animator animator;
    private float timer;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        ResetTimer();
    }

    void Update()
    {
        if (animator == null) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            animator.SetTrigger("Idle2");
            ResetTimer();
        }
    }

    void ResetTimer()
    {
        timer = Random.Range(minDelay, maxDelay);
    }
}