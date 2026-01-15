using UnityEngine;

public class WobbleAnimation : MonoBehaviour
{
    public float wobbleScale = 1.05f;  // How far it grows before shrinking
    public float duration = 0.5f;      // Time it takes to scale up or down
    public float delay = 0.3f;         // Random delay so not all wobble at once

    void Start()
    {
        // Log initial scale for debugging
        Debug.Log($"{gameObject.name} scale at Start: {transform.localScale}");

        // Force the scale to start from (1,1,1) to avoid popping issues
        transform.localScale = Vector3.one;

        AnimateWobble();
    }

    void AnimateWobble()
    {
        LeanTween.scale(gameObject, Vector3.one * wobbleScale, duration)
                 .setEaseInOutSine()
                 .setLoopPingPong()
                 .setDelay(Random.Range(0f, delay));  // Random delay
    }
}
