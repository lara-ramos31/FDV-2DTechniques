using UnityEngine;

public class FixedCamScrolling : MonoBehaviour
{
    public GameObject mainBackground;
    public GameObject auxBackground;
    public float scrollSpeed = 0.1f;
    public Vector3 widthVector;
    private Vector3 initialPos;
    private float spriteWidth;

    void Start() {
        spriteWidth = mainBackground.GetComponent<SpriteRenderer>().bounds.size.x;
        widthVector = new(spriteWidth, 0, 0);
        initialPos = mainBackground.transform.position;
        auxBackground.transform.position = initialPos + widthVector;
    }

    void Update() {
        mainBackground.transform.position -= Time.deltaTime * scrollSpeed * widthVector;
        auxBackground.transform.position -= Time.deltaTime * scrollSpeed * widthVector;
        if (mainBackground.transform.position.x < (initialPos - widthVector).x) {
            // swap
            (mainBackground, auxBackground) = (auxBackground, mainBackground);
            // auxBackground is outside, let's place it where it should be
            auxBackground.transform.position = mainBackground.transform.position + widthVector;
        }
    }
}
