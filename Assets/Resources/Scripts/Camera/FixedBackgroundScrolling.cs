using UnityEngine;

[RequireComponent (typeof (Camera))]
public class FixedBackgroundScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public GameObject auxBackground;
    public float scrollSpeed = 0.1f;
    public Vector3 widthVector;
    public float cameraWidth;
    private Vector3 initialPos;
    private float spriteWidth;
    private Camera camera;

    void Start() {
        spriteWidth = mainBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        widthVector = new(spriteWidth, 0, 0);
        camera = GetComponent<Camera>();
        cameraWidth = camera.orthographicSize * camera.aspect;
        initialPos = transform.position;
        initialPos.z = 0;
        mainBackground.transform.position = initialPos;
        // initialPos = mainBackground.transform.position;
        auxBackground.transform.position = initialPos + widthVector;
    }

    void Update() {
        if (transform.position.x + cameraWidth > (mainBackground.transform.position + widthVector/2).x) {
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
            auxBackground.transform.position = mainBackground.transform.position + widthVector;
        }
        if (transform.position.x - cameraWidth < (mainBackground.transform.position - widthVector/2).x) {
            auxBackground.transform.position = mainBackground.transform.position - widthVector;            
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
        }
     }
}
