using UnityEngine;

[RequireComponent (typeof (Camera))]
public class TextureDisplacementScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public float scrollSpeed = 0.1f;
    public float deltaScale = 0.02f;
    private Vector3 position;
    private Vector2 textureOffset;
    private Renderer backgroundRenderer;
    private Material backgroundMaterial;
    private float oldX;

    void Start() {
        backgroundRenderer = mainBackground.GetComponent<Renderer>();
        backgroundMaterial = backgroundRenderer.material;
        textureOffset = new(0, 0);
        oldX = transform.position.x;
    }

    void Update() {
        (position.x, position.y) = (transform.position.x, transform.position.y);
        position.z = mainBackground.transform.position.z;
        mainBackground.transform.position = position;
        textureOffset.x += scrollSpeed * Time.deltaTime + (position.x - oldX) * deltaScale;
        textureOffset.x %= 1f; // remove integer part
        backgroundMaterial.mainTextureOffset = textureOffset;
        oldX = transform.position.x;
    }
}
