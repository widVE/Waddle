
using UnityEngine;
using TMPro;

public class DelayedWorldText : MonoBehaviour
{
    [Header("Text")]
    public TMP_Text textObject;

    [TextArea(2, 5)]
    public string message = "Hello World!";

    [Header("Distance Trigger")]
    public Transform targetObject;

    // Optional Transform to use instead of worldPosition.
    public Transform positionTransform;

    public Vector3 worldPosition;
    public float triggerDistance = 1f;

    [Header("Interruption")]
    [Tooltip("How long the distance-triggered bubble remains visible. 0 = manual dismissal.")]
    public float displayDuration = 3f;

    public GameObject quadObject;

    private bool hasTriggered;

    public bool HasTriggered => hasTriggered;

    private void Awake()
    {
        if (textObject == null)
            textObject = GetComponentInChildren<TMP_Text>();

        if (textObject == null)
        {
            Debug.LogError(
                "DelayedWorldText: No TMP_Text assigned.",
                this
            );

            enabled = false;
            return;
        }

        textObject.gameObject.SetActive(false);
    }

    public void DisplayFromManager()
    {
        if (textObject == null)
            return;

        textObject.text = message;
        textObject.gameObject.SetActive(true);

        if (quadObject != null)
            quadObject.SetActive(true);
    }

    public void HideFromManager()
    {
        if (textObject != null)
            textObject.gameObject.SetActive(false);

        if (quadObject != null)
            quadObject.SetActive(false);
    }

    public void MarkTriggered()
    {
        hasTriggered = true;
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}
