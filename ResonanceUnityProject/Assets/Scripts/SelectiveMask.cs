using UnityEngine;

[ExecuteInEditMode]
public class SelectiveGrayscale : MonoBehaviour
{
    public Material grayscaleMaterial;   // Material using the grayscale shader
    public RenderTexture maskTexture;    // Texture rendered by the Mask Camera

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (grayscaleMaterial != null)
        {
            grayscaleMaterial.SetTexture("_MaskTex", maskTexture);
            Graphics.Blit(src, dest, grayscaleMaterial);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
}