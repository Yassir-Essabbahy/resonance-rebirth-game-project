using System.Collections;
using UnityEngine;

public class EnemyDeathOnReturn : MonoBehaviour
{
    public float deathAnimDuration = 1.5f;
    public float fadeDuration = 1.2f;
    

    void Start()
    {
        if (PlayerPrefs.GetInt("PlayerWon", 0) == 1)
        {
            PlayerPrefs.SetInt("PlayerWon", 0); // reset
            StartCoroutine(PlayDeath());
        }
    }

    IEnumerator PlayDeath()
    {
        Animator anim = GetComponent<Animator>();

        if (anim != null)
            anim.SetTrigger("Death");

        yield return new WaitForSeconds(deathAnimDuration);

        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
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