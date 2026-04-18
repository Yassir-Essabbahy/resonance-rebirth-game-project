using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CombatTrigger : MonoBehaviour
{
    public CinemachineCamera normalCam;
    public CinemachineCamera transitionCam;

    [Header("Transition")]
    public float blendTime = 0.6f;

    bool inCombat;

    public void StartCinematic()
    {
        if (inCombat) return;
        inCombat = true;

        normalCam.Priority = 0;
        transitionCam.Priority = 20;

        Time.timeScale = 0f;

        StartCoroutine(TransitionRoutine());
    }

    IEnumerator TransitionRoutine()
    {

        yield return new WaitForSecondsRealtime(blendTime);




        SceneManager.LoadScene("fightScene");
        Time.timeScale = 1f;
    }
}