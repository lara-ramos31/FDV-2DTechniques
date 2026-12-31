using UnityEngine;

[RequireComponent (typeof (Camera))]
public class ParallaxOffset : MonoBehaviour
{
    public GameObject[] mainBackground;
    public float scrollSpeed = 0.1f;
    public float deltaScale = 0.02f;

    private Vector3 pos;
    private Vector3 oldPos;
    private Vector2[] textureOffset;
    private Renderer[] backgroundRenderer;
    private Material[] backgroundMaterial;

    void Start() {
        int len = mainBackground.Length;
        backgroundRenderer = new Renderer[len];
        backgroundMaterial = new Material[len];
        oldPos = transform.position;
        textureOffset = new Vector2[len];
        for (int i = 0; i < mainBackground.Length; i++) {
            backgroundRenderer[i] = mainBackground[i].GetComponent<Renderer>();
            backgroundMaterial[i] = backgroundRenderer[i].material;
            textureOffset[i].Set(0, 0);
        }
    }

    void Update() {
        pos = transform.position;
        Vector3 delta = pos - oldPos;
        delta.z = 0;
        for (int i = 0; i < mainBackground.Length; i++) {
            mainBackground[i].transform.position += delta;
            textureOffset[i].x += scrollSpeed * i * Time.deltaTime + delta.x * deltaScale;
            textureOffset[i].x %= 1f; // remove integer part
            backgroundMaterial[i].mainTextureOffset = textureOffset[i];
        }
        oldPos = pos;
    }
}
