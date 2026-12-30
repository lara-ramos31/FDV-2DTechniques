# FDV-2DTechniques

*Fundamentos del Desarrollo de Videojuegos*' assignment: Backgrounds, Pooling, Optimization.

![The assignment's demo scene](Media/demo.gif)

> Reuse the Unity 2D project you've been working on. This session's objective is to familiarize yourself with the techniques used for background scrolling, object pooling and general optimization.

## Table of contents
1. [Task 1](#task-1)
2. [Task 2](#task-2)
3. [Task 3](#task-3)
4. [Task 4](#task-4)
5. [Task 5](#task-5)
6. [Task 6](#task-6)
7. [Task 7](#task-7)

## Task 1

> Apply a scrolling background to your scene using the fixed camera technique.

For this assignment, I'll be using independent test scenes for the different techniques. I used Kenney's [Background Elements Remastered pack](https://kenney.nl/assets/background-elements-remastered) for this scrolling background. This first method assumes that a single background is big enough to cover the screen on its own, **otherwise the proposed swap condition will not work seamlessly**. I implemented the swapping logic in a new [FixedCamScrolling](Assets/Resources/Scripts/Camera/FixedCamScrolling.cs) script:

```c#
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
```

As you can see, only the `mainBackground` needs to be properly placed in the scene. The auxiliary background's position is corrected upon starting the game.

![The scene with the fixed-camera background scrolling](Media/task1.gif)

## Task 2

> Apply a scrolling background to your scene using the static background technique.

For this method, I use logic that works when the camera moves to the left or to the right of the main background. In a new [FixedBackgroundScrolling script](Assets/Resources/Scripts/Camera/FixedBackgroundScrolling.cs) I update the auxiliary background as needed:

```c#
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
```

![The scene with the fixed background logic](Media/task2.gif)

## Task 3

> Apply a scrolling background to your scene using the texture displacement technique.

For this final scrolling method, I mixed the other two approaches: the background auto-scrolls to the right, and it also follows the camera. This is done in [`TextureDisplacementScrolling`](Assets/Resources/Scripts/Camera/TextureDisplacementScrolling.cs):

```c#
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
```

The final effect is quite convincing:

![The scene with the texture displacement approach](Media/task3.gif)

## Task 4

> Apply the parallax effect using the scrolling technique in which you move continuously the background position.

This next effect combines task 1's and task 2's methods, but instead of having a single background image we now have multiple layers, each giving the impression of different "depths". It is the new [`ParallaxPosition`](Assets/Resources/Scripts/Camera/ParallaxPosition.cs):

```c#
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
```

Instead of handling just a main background and an auxiliary one, we keep track of two arrays of background layers. Each background moves independently at a different speed (except the farthest one, which doesn't move). Since the backgrounds now scroll independently from the camera, we have to check whether they might have moved outside of their expected ranges. The effect is thus properly achieved:

![The scene with the scrolling parallax effect by updating positions](Media/task4.gif)

Note: the parallax layers were obtained from the ["Cartoon Parallax 2D Backgrounds"](https://opengameart.org/content/parallax-2d-backgrounds) asset pack from [OpenGameArt.org](https://opengameart.org).

## Task 5

> Apply the parallax effect using texture offsets.

Like for the previous task, this next one simply extends task 3's `TextureDisplacementScrolling` to use multiple layers:

```c#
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
        for (int i = 0; i < mainBackground.Length; i++) {
            mainBackground[i].transform.position += delta;
            textureOffset[i].x += scrollSpeed * i * Time.deltaTime + delta.x * deltaScale;
            textureOffset[i].x %= 1f; // remove integer part
            backgroundMaterial[i].mainTextureOffset = textureOffset[i];
        }
        oldPos = pos;
    }
}
```

The result works as expected:

![The scene with the scrolling parallax effect by using texture offsets](Media/task5.gif)

## Task 6

> In your 2D scene create a prefab that serves as a base to generate a certain object type that you'll use to do **object pooling** that you'll collect automatically in your scene. When an object is collected it must be placed in the pool and stop being shown. This object will be available in the pool. In the scene, whenever possible, you must set a fixed amount of objects until the amount of not deleted objects is lower than that quantity. Recall that to generate objects you can use the `Instantiate` method. Already-created objects can be active or not (use `SetActive`). 

## Task 7

> Review the code from your previous assignment and point out possible performance-related improvements. 