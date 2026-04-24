using System.Collections;
using UnityEngine;

public class EnemyDeathOnReturn : MonoBehaviour
{
    public float deathAnimDuration = 1.5f;
    public float fadeDuration = 1.2f;

    [Header("Story")]
    [Tooltip("Flag to set in StoryManager when this enemy finishes dying. " +
             "Use StoryManager.FLAG_FIGHT1_WON, FLAG_FIGHT2_WON, etc. Leave empty to skip.")]
    public string storyFlagOnDeath = "";

    private string myID;
    private bool isDying = false;

    void Start()
    {
        var collision = GetComponent<EnemyCollision>();
        if (collision == null) return;

        myID = collision.enemyID;

        if (GameSessionData.DefeatedEnemies.Contains(myID))
        {
            gameObject.SetActive(false);
            return;
        }

        if (PlayerPrefs.GetInt("PlayerWon", 0) == 1 &&
            PlayerPrefs.GetString("LastEncounteredEnemy", "") == myID)
        {
            isDying = true;

            GameSessionData.DefeatedEnemies.Add(myID);

            PlayerPrefs.DeleteKey("PlayerWon");
            PlayerPrefs.DeleteKey("LastEncounteredEnemy");

            StartCoroutine(PlayDeath());
        }
    }

    public bool IsDying() => isDying;

    IEnumerator PlayDeath()
    {
        isDying = true;

        EnemyCollision collision = GetComponent<EnemyCollision>();
        if (collision != null) collision.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.SetTrigger("Death");

        yield return new WaitForSeconds(deathAnimDuration);

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);

            foreach (Renderer r in renderers)
            {
                foreach (Material mat in r.materials)
                {
                    if (mat.HasProperty("_Color"))
                    {
                        Color c = mat.color;
                        c.a = alpha;
                        mat.color = c;
                    }
                }
            }

            yield return null;
        }

        // ── Set story flag once the enemy is fully gone ───────────────────────
        if (!string.IsNullOrEmpty(storyFlagOnDeath) && StoryManager.Instance != null)
            StoryManager.Instance.SetFlag(storyFlagOnDeath);

        gameObject.SetActive(false);
    }
}