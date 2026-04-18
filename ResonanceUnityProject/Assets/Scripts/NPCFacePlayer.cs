using UnityEngine;

/// <summary>
/// Attach to any NPC. Makes them:
///   - Smoothly face the player when in range
///   - Gently bob up and down while idle
///   - React with a bounce when the player enters their range
///
/// FIXES in this version:
///   • flipFacing = true → fixes the 180° wrong-direction bug (model faces away)
///   • ReactBounce no longer fights with the idle bob
/// </summary>
public class NPCFacePlayer : MonoBehaviour
{
    [Header("Look At")]
    public float lookRange  = 8f;
    public float lookSpeed  = 3f;
    [Tooltip("Only rotates on Y axis — won't tilt up/down toward player.")]
    public bool  lockPitch  = true;

    [Header("Facing Fix")]
    [Tooltip("Enable this if the NPC faces AWAY from the player (180° bug). " +
             "This happens when the model's 'front' is its -Z axis.")]
    public bool flipFacing  = true;   // ← set true if you had the 180° problem

    [Header("Idle Bob")]
    public float bobSpeed   = 1.2f;
    public float bobAmount  = 0.06f;

    [Header("Proximity React")]
    [Tooltip("Player enters this radius → NPC does a small bounce.")]
    public float reactRange = 3.5f;

    // ── internals ──────────────────────────────────────────────────────────────
    private Transform playerTransform;
    private Vector3   startPos;
    private float     bobOffset;      // current bob Y contribution
    private float     reactOffset;    // current react Y contribution (separate from bob)
    private bool      hasReacted    = false;
    private bool      playerInRange = false;
    private float     bobPhase;

    // ══════════════════════════════════════════════════════════════════════════
    void Start()
    {
        startPos = transform.position;
        bobPhase = Random.Range(0f, Mathf.PI * 2f); // desync from other NPCs

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTransform = p.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);

        // ── Bob (stored as an offset, not baked into startPos) ─────────────────
        bobOffset = Mathf.Sin(Time.time * bobSpeed + bobPhase) * bobAmount;

        // ── Apply combined offsets ─────────────────────────────────────────────
        // reactOffset is written by the coroutine; both add on top of startPos.
        transform.position = startPos + Vector3.up * (bobOffset + reactOffset);

        // ── Face player ────────────────────────────────────────────────────────
        if (dist <= lookRange)
        {
            Vector3 dir = playerTransform.position - transform.position;
            if (lockPitch) dir.y = 0f;

            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(dir);

                // flipFacing adds 180° so the NPC's face (not back) points at the player
                if (flipFacing) target *= Quaternion.Euler(0f, 180f, 0f);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation, target, Time.deltaTime * lookSpeed);
            }
        }

        // ── React bounce ───────────────────────────────────────────────────────
        bool nowInRange = dist <= reactRange;
        if (nowInRange && !playerInRange && !hasReacted)
        {
            hasReacted = true;
            StartCoroutine(ReactBounce());
        }
        playerInRange = nowInRange;
    }

    System.Collections.IEnumerator ReactBounce()
    {
        float dur = 0.3f, t = 0f;

        // Bump up
        while (t < dur)
        {
            t += Time.deltaTime;
            // reactOffset is applied ON TOP of the bob in Update — no conflict
            reactOffset = Mathf.Sin((t / dur) * Mathf.PI) * 0.18f;
            yield return null;
        }
        reactOffset = 0f;

        // Allow re-react after player leaves and comes back
        yield return new WaitForSeconds(4f);
        hasReacted = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.2f);
        Gizmos.DrawSphere(transform.position, lookRange);
        Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, reactRange);
    }
}