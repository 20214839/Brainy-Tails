using UnityEngine;
using UnityEngine.UI;

public class FixLearningButtonLayout : MonoBehaviour
{
    [Header("Settings")]
    public Vector2 targetSize = new Vector2(250, 250); // Desired button size
    public bool applyToChildren = true;
    public bool runOnStart = true; // Auto-run when the scene starts

    void Start()
    {
        if (runOnStart)
        {
            FixLayout();
        }
    }

    [ContextMenu("Fix Layout Now")]
    public void FixLayout()
    {
        if (!applyToChildren)
        {
            FixButton(transform);
            Debug.Log("Fixed only this GameObject");
        }
        else
        {
            foreach (Transform child in transform)
            {
                FixButton(child);
            }
            Debug.Log("Fixed all children under: " + name);
        }
    }

    private void FixButton(Transform buttonTransform)
    {
        RectTransform rt = buttonTransform.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.sizeDelta = targetSize;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localPosition = Vector3.zero;
            rt.localScale = Vector3.one;
        }

        // Fix the image if it exists
        Image img = buttonTransform.GetComponentInChildren<Image>();
        if (img != null)
        {
            img.preserveAspect = true;
        }
    }
}
