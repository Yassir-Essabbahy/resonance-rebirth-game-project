using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    public CombatTrigger cameraManager;

    private void OnTriggerEnter(Collider other)
    {
        cameraManager.StartCinematic();
    }
}