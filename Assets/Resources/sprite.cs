using UnityEngine;

public class SpriteScreenSize : MonoBehaviour
{
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        // Get the world-space bounds of the sprite
        Bounds bounds = sr.bounds;

        // Get the main camera
        Camera cam = Camera.main;

        // Convert world positions of the bounds to screen positions
        Vector3 minScreen = cam.WorldToScreenPoint(bounds.min);
        Vector3 maxScreen = cam.WorldToScreenPoint(bounds.max);

        // Calculate the size in screen pixels
        Vector2 screenSize = maxScreen - minScreen;
        screenSize = new Vector2(Mathf.Abs(screenSize.x), Mathf.Abs(screenSize.y));

        Debug.Log("Sprite screen size (in pixels): " + screenSize);
    }
}