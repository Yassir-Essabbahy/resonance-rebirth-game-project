using System.Collections;
using UnityEngine;

/// <summary>
/// Attach to your Enemy GameObject (same one as EnemyCollision).
/// The enemy walks between waypoints automatically, bobs while idle,
/// and pauses briefly at each stop.
///
/// SETUP:
///   1. Attach this script to your Enemy GameObject.
///   2. In the scene, create empty GameObjects to mark patrol points.
///      (GameObject → Create Empty, place them around your city.)
///   3. Drag those empty GameObjects into the "Waypoints" array in the Inspector.
///   4. Done — press Play and the enemy will start wandering.
///
/// TIPS:
///   - Use 4–8 waypoints spread around your city for natural movement.
///   - Enable "randomOrder" to make the path less predictable.
///   - The enemy pauses at each waypoint (pauseDuration) before moving on.
///   - Call StopWandering() / ResumeWandering() from EnemyCollision during dialogue.
/// </summary>
public class EnemyWander : MonoBehaviour
{
    [Header("Waypoints")]
    [Tooltip("Place empty GameObjects around your city and drag them here.")]
    public Transform[] waypoints;

    [Tooltip("Randomise the order the enemy visits waypoints.")]
    public bool randomOrder = false;

    [Header("Movement")]
    public float moveSpeed      = 2.5f;
    [Tooltip("How close the enemy must get before it considers a waypoint reached.")]
    public float arrivalRadius  = 0.4f;

    [Header("Pausing at each stop")]
    public float pauseDuration  = 1.8f;
    [Tooltip("Small random variation added to pause duration (makes it feel alive).")]
    public float pauseVariance  = 0.6f;

    [Header("Idle Bob (while paused)")]
    public float bobSpeed   = 1.1f;
    public float bobAmount  = 0.05f;

    [Header("Rotation")]
    [Tooltip("How fast the enemy turns to face its next waypoint.")]
    public float turnSpeed  = 4f;

    [Header("animation")]
    public Animator animator;

    // ── internals ──────────────────────────────────────────────────────────────
    private int       currentWaypoint = 0;
    private bool      isWandering     = true;
    private bool      isPaused        = false;
    private Vector3   startPos;
    private float     bobPhase;
    private Coroutine wanderRoutine;

    // ══════════════════════════════════════════════════════════════════════════
void Start()
{
    if (!string.IsNullOrEmpty(GetComponent<EnemyCollision>()?.enemyID))
    {
        string id = GetComponent<EnemyCollision>().enemyID;

        if (PlayerPrefs.HasKey("EnemyResX_" + id))
        {
            float x = PlayerPrefs.GetFloat("EnemyResX_" + id);
            float y = PlayerPrefs.GetFloat("EnemyResY_" + id);
            float z = PlayerPrefs.GetFloat("EnemyResZ_" + id);
            float rotY = PlayerPrefs.GetFloat("EnemyResRotY_" + id);

            transform.position = new Vector3(x, y, z);
            transform.rotation = Quaternion.Euler(0, rotY, 0);
        }
    }

    // your existing code below
    startPos = transform.position;
    bobPhase = Random.Range(0f, Mathf.PI * 2f);

    if (waypoints != null && waypoints.Length > 0)
        wanderRoutine = StartCoroutine(WanderLoop());

    if (animator == null)
        animator = GetComponentInChildren<Animator>();
}

    void Update()
    {
        // Idle bob when paused (same pattern as NPCFacePlayer)
        if (isPaused)
        {
            float bobY = Mathf.Sin(Time.time * bobSpeed + bobPhase) * bobAmount;
            transform.position = new Vector3(
                transform.position.x,
                startPos.y + bobY,
                transform.position.z);
        }
    }

    // ── Public API (called by EnemyCollision) ─────────────────────────────────

    public void StopWandering()
    {
        isWandering = false;
        if (wanderRoutine != null)
        {
            StopCoroutine(wanderRoutine);
            wanderRoutine = null;
        }
        isPaused = false;
    }

    public void ResumeWandering()
    {
        isWandering = true;
        startPos    = transform.position; // re-anchor bob to current position
        if (waypoints != null && waypoints.Length > 0)
            wanderRoutine = StartCoroutine(WanderLoop());
    }

    // ── Wander loop ───────────────────────────────────────────────────────────

    IEnumerator WanderLoop()
    {
        while (isWandering)
        {
            if (waypoints == null || waypoints.Length == 0) yield break;

            Transform target = waypoints[currentWaypoint];
            if (target == null)
            {
                AdvanceWaypoint();
                yield return null;
                continue;
            }

            // ── Walk toward current waypoint ───────────────────────────────────
            isPaused = false;
            while (isWandering)
            {
                Vector3 flatSelf   = new Vector3(transform.position.x, 0, transform.position.z);
                Vector3 flatTarget = new Vector3(target.position.x,    0, target.position.z);
                float   dist       = Vector3.Distance(flatSelf, flatTarget);

                if (dist <= arrivalRadius) break;

                // Move
                Vector3 dir    = (flatTarget - flatSelf).normalized;
                Vector3 move   = dir * moveSpeed * Time.deltaTime;
                transform.position += new Vector3(move.x, 0, move.z);

                // Keep Y at start height (ground level)
                Vector3 pos = transform.position;
                pos.y       = startPos.y;
                transform.position = pos;
                // startPos    = pos; // update so bob anchors here

                // Smooth rotation to face direction of travel
                if (dir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation, targetRot, Time.deltaTime * turnSpeed);
                }

                yield return null;
                animator.SetBool("isWalking", true);
            }

            if (!isWandering) yield break;

            // ── Arrived — pause and bob ────────────────────────────────────────
            isPaused = true;
            float pause = pauseDuration + Random.Range(-pauseVariance, pauseVariance);
            pause = Mathf.Max(0.3f, pause);
            yield return new WaitForSeconds(pause);

            AdvanceWaypoint();
        }
    }

    void AdvanceWaypoint()
    {
        if (randomOrder)
        {
            // Pick a different waypoint at random
            int next = currentWaypoint;
            if (waypoints.Length > 1)
                while (next == currentWaypoint)
                    next = Random.Range(0, waypoints.Length);
            currentWaypoint = next;
        }
        else
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }
    }

    // ── Editor helpers ─────────────────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        if (waypoints == null) return;
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.8f);
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawSphere(waypoints[i].position, 0.25f);
            if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
                Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
        // Close the loop
        if (waypoints.Length > 1 && waypoints[0] != null && waypoints[waypoints.Length - 1] != null)
            Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
    }
}