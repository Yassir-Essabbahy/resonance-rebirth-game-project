using System.Collections;
using UnityEngine;

public class EnemyDeathOnReturn : MonoBehaviour
{
    public float deathAnimDuration = 1.5f;
    public float fadeDuration = 1.2f;
    // private GameSessionData sessionData;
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
    isDying = true; // 🚨 IMPORTANT

    GameSessionData.DefeatedEnemies.Add(myID);

    PlayerPrefs.DeleteKey("PlayerWon");
    PlayerPrefs.DeleteKey("LastEncounteredEnemy");

    StartCoroutine(PlayDeath());
}
}
public bool IsDying()
{
    return isDying;
}

    IEnumerator PlayDeath()
    {
        isDying = true;
        // GetComponentInChildren also checks the object itself, so this works for any setup
        EnemyCollision collision = GetComponent<EnemyCollision>();
if (collision != null)
{
    collision.enabled = false;
}

Collider col = GetComponent<Collider>();
if (col != null)
{
    col.enabled = false;
}
            Animator anim = GetComponentInChildren<Animator>();

        if (anim != null)
            anim.SetTrigger("Death");

        yield return new WaitForSeconds(deathAnimDuration);

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;  // unscaled so it works even if timeScale was touched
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

        gameObject.SetActive(false);
    }
}