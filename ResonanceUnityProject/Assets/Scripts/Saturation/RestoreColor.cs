using UnityEngine;

public class RestoreColor : MonoBehaviour
{
    public Material greyMaterial; 
    private Material originalMaterial;
    private Renderer rend;
    private Transform player;

    void Start()
    {
        rend = GetComponent<Renderer>();
        
        if (rend != null)
        {
            originalMaterial = rend.material; 
            rend.material = greyMaterial; 
        }
        else
        {
            this.enabled = false;
            return;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null || rend == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= ColorManager.currentRadius)
        {
            rend.material = originalMaterial; 
            this.enabled = false;
        }
    }
}