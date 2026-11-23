using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Billboard : MonoBehaviour {
    // Set this in the Inspector to choose which image appears on the billboard.
    [SerializeField] private string imageUrl = "";

    void Start() {
        // Apply the material only after the image has finished downloading.
        ImageManager.Instance.GetWebImage(imageUrl, tex => {
            Renderer r = GetComponent<Renderer>();
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit != null) {
                Material m = new Material(unlit);
                m.SetTexture("_BaseMap", tex);
                r.material = m;
            } else {
                // Use the existing material if the URP shader is unavailable.
                r.material.mainTexture = tex;
            }
        });
    }
}