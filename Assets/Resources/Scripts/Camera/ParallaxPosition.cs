using UnityEngine;

[RequireComponent (typeof (Camera))]
public class ParallaxPosition : MonoBehaviour
{
    public GameObject[] mainBackground;
    public GameObject[] auxBackground;
    public float baseScrollSpeed = 0.1f;
    public Vector3[] widthVector;
    public float cameraWidth;
    private Vector3 initialPos;
    private Vector3 scroll;
    private Camera camera;

    void Start() {
        widthVector = new Vector3[mainBackground.Length];
        for (int i = 0; i < mainBackground.Length; i++) {
            float spriteWidth = mainBackground[i].GetComponent<SpriteRenderer>().bounds.size.x;
            widthVector[i] = new(spriteWidth, 0, 0);
            Vector3 initialPos = mainBackground[i].transform.position;
            initialPos.z = 0;
            mainBackground[i].transform.position = initialPos;
            auxBackground[i].transform.position = initialPos + widthVector[i];
        }
        camera = GetComponent<Camera>();
        cameraWidth = camera.orthographicSize * camera.aspect;
    }

    void Update() {
        for (int i = 0; i < mainBackground.Length; i++) {
            // Scrolling effect
            scroll = Time.deltaTime * baseScrollSpeed * i * widthVector[i];
            mainBackground[i].transform.position -= scroll;
            auxBackground[i].transform.position -= scroll;

            float halfWidth = widthVector[i].x * 0.5f;
            float leftBound = transform.position.x - cameraWidth;
            float rightBound = transform.position.x + cameraWidth;

            Transform main = mainBackground[i].transform;
            Transform aux = auxBackground[i].transform;

            // Moving left
            if (main.position.x + halfWidth < leftBound && aux.position.x >= main.position.x) {
                main.position = aux.position + widthVector[i];
                (mainBackground[i], auxBackground[i]) = (auxBackground[i], mainBackground[i]);
            } else if (aux.position.x + halfWidth < leftBound && main.position.x >= aux.position.x) {
                aux.position = main.position + widthVector[i];
            }

            // Moving right
            if (main.position.x - halfWidth > rightBound && aux.position.x <= main.position.x) {
                main.position = aux.position - widthVector[i];
                (mainBackground[i], auxBackground[i]) = (auxBackground[i], mainBackground[i]);
            } else if (aux.position.x - halfWidth > rightBound && main.position.x <= aux.position.x) {
                aux.position = main.position - widthVector[i];
            }
        }
    }
}
