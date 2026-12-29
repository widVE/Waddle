
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Numerics;

public class SpeechBubbleManager : MonoBehaviour
{
    [System.Serializable]
    public class SpeechEntry
    {
        public DelayedWorldText bubble;
        [Min(0)] public float delay;
    }

    [Header("Timed Dialogue")]
    public List<SpeechEntry> dialogue = new List<SpeechEntry>();

    [Header("Distance Triggers")]
    public List<DelayedWorldText> distanceTriggers =
        new List<DelayedWorldText>();

    private Coroutine dialogueCoroutine;

    public DelayedWorldText ActiveBubble { get; private set; }

    private DelayedWorldText activeInterrupt;
    private DelayedWorldText currentSequenceBubble;

    private float interruptEndTime;
    private float nextSequenceDueTime;

    private bool dialogueRunning;

    [SerializeField]
    bool _startWithinDistance = false;

    [SerializeField]

    Transform _startTransform;

    [SerializeField]
    float _startDistance = 1f;

    bool _started = false;

    private void Update()
    {
        if(_startWithinDistance)
        {
            if(UnityEngine.Vector3.Distance(_startTransform.position, gameObject.transform.position) < _startDistance)
            {
                if(!dialogueRunning && !_started)
                {
                    StartDialogue();
                    _started = true;
                }
            }

            if(dialogueRunning)
            {
                CheckDistanceTriggers();
                CheckInterruptEnd();
            }
        }
        else
        {
            CheckDistanceTriggers();
            CheckInterruptEnd();
        }
    }

    // --------------------------------------------------
    // TIMED DIALOGUE
    // --------------------------------------------------

    void Start()
    {
        if(!_startWithinDistance)
        {
            StartDialogue();
        }
    }

    public void StartDialogue()
    {
        StopDialogue();

        dialogueRunning = true;
        currentSequenceBubble = null;

        dialogueCoroutine = StartCoroutine(PlayDialogue());
    }

    private IEnumerator PlayDialogue()
    {
        float previousStartTime = Time.time;

        foreach (SpeechEntry entry in dialogue)
        {
            if (entry.bubble == null)
                continue;

            float dueTime = previousStartTime + entry.delay;

            nextSequenceDueTime = dueTime;

            while (Time.time < dueTime)
                yield return null;

            // Wait for distance interruption to finish.
            while (activeInterrupt != null)
                yield return null;

            ShowTimedBubble(entry.bubble);

            previousStartTime = Time.time;
        }

        nextSequenceDueTime = float.PositiveInfinity;
        dialogueRunning = false;
        dialogueCoroutine = null;
    }

    private void ShowTimedBubble(DelayedWorldText bubble)
    {
        if (ActiveBubble != null && ActiveBubble != bubble)
            ActiveBubble.HideFromManager();

        ActiveBubble = bubble;
        currentSequenceBubble = bubble;

        bubble.DisplayFromManager();
    }

    // --------------------------------------------------
    // DISTANCE INTERRUPTIONS
    // --------------------------------------------------

    private void CheckDistanceTriggers()
    {
        if (activeInterrupt != null)
            return;

        foreach (DelayedWorldText bubble in distanceTriggers)
        {
            if (bubble == null || bubble.HasTriggered)
                continue;

            if (bubble.targetObject == null)
                continue;

            UnityEngine.Vector3 destination = bubble.worldPosition;

            if (bubble.positionTransform != null)
                destination = bubble.positionTransform.position;

            float distance = UnityEngine.Vector3.Distance(
                bubble.targetObject.position,
                destination
            );

            if (distance <= bubble.triggerDistance)
            {
                TriggerInterrupt(bubble);
                break;
            }
        }
    }

    private void TriggerInterrupt(DelayedWorldText bubble)
    {
        bubble.MarkTriggered();

        // Hide whatever is currently visible.
        if (ActiveBubble != null)
            ActiveBubble.HideFromManager();

        activeInterrupt = bubble;
        ActiveBubble = bubble;

        bubble.DisplayFromManager();

        interruptEndTime = bubble.displayDuration > 0
            ? Time.time + bubble.displayDuration
            : float.PositiveInfinity;
    }

    private void CheckInterruptEnd()
    {
        if (activeInterrupt == null)
            return;

        if (Time.time < interruptEndTime)
            return;

        EndDistanceInterrupt(activeInterrupt);
    }

    public void EndDistanceInterrupt(DelayedWorldText bubble)
    {
        if (activeInterrupt != bubble)
            return;

        bubble.HideFromManager();

        activeInterrupt = null;
        ActiveBubble = null;

        // Advance the dialogue timing reference.
        // The next dialogue entry will appear immediately
        // if its scheduled time has already passed.
        nextSequenceDueTime = Time.time;
    }

    // --------------------------------------------------
    // GENERAL CONTROL
    // --------------------------------------------------

    public void StopDialogue()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }

        dialogueRunning = false;

        if (ActiveBubble != null)
            ActiveBubble.HideFromManager();

        if (activeInterrupt != null)
            activeInterrupt.HideFromManager();

        ActiveBubble = null;
        activeInterrupt = null;
        currentSequenceBubble = null;
    }

    public void HideAll()
    {
        StopDialogue();
    }
}
