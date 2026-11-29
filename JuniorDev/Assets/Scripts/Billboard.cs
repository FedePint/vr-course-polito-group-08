using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    // LateUpdate runs after the camera finishes moving each frame, preventing jitter
    void LateUpdate()
    {
        if (mainCamera == null) return;

        // Matches the camera's rotation so the sprite always faces the player
        transform.eulerAngles = new Vector3(0f, mainCamera.transform.eulerAngles.y, 0f);
    }
}