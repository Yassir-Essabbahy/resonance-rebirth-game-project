using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Speaker")]
    public string speakerName = "???";
    public Sprite portrait;

    [Header("Dialogue Lines")]
    [TextArea(2, 5)]
    public string[] lines;

    [Header("Interaction")]
    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Story Conditions")]
    public string requireFlag = "";
    public string setFlagOnEnd = "";
    public bool triggerOnce = true;

    // ── state ──
    private Transform player;
    private bool inRange;
    private bool triggered;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;
        if (triggerOnce && triggered) return;

        float dist = Vector3.Distance(transform.position, player.position);
        bool nowInRange = dist <= interactRange;

        // ENTER range
        if (nowInRange && !inRange)
        {
            InteractPulse.Show(transform);
        }

        // EXIT range
        if (!nowInRange && inRange)
        {
            InteractPulse.Hide();
        }

        inRange = nowInRange;

        if (inRange && Input.GetKeyDown(interactKey))
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        if (DialogueManager.Instance == null) return;

        triggered = true;

        InteractPulse.Instance?.OnPressed();
        InteractPulse.Hide();

        Sprite[] p = portrait != null ? new Sprite[] { portrait } : null;

        DialogueManager.OnDialogueEnd += OnEnd;

        DialogueManager.Instance.StartDialogue(
            speakerName,
            lines,
            p
        );
    }

    void OnEnd()
    {
        DialogueManager.OnDialogueEnd -= OnEnd;

        if (!string.IsNullOrEmpty(setFlagOnEnd))
            StoryManager.Instance?.SetFlag(setFlagOnEnd);
    }
}