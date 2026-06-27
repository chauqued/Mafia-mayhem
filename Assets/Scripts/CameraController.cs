using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Attach to CameraSystem GameObject
public class CameraController : MonoBehaviour
{
    public List<Transform> cameraViews; // assign room camera positions / transforms
    public int currentIndex = 0;
    public Image viewImage; // UI image representing camera view (optional)
    public PowerSystem powerSystem;
    private bool controlEnabled = true;

    void Start()
    {
        UpdateView();
    }

    void Update()
    {
        if (!controlEnabled) return;
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            NextView();
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            PrevView();
        }
    }

    public void EnableControl(bool enabled) {
        controlEnabled = enabled;
    }

    public void NextView()
    {
        currentIndex = (currentIndex + 1) % cameraViews.Count;
        UpdateView();
        if (powerSystem) powerSystem.ConsumeForCameraSwitch();
    }

    public void PrevView()
    {
        currentIndex = (currentIndex - 1 + cameraViews.Count) % cameraViews.Count;
        UpdateView();
        if (powerSystem) powerSystem.ConsumeForCameraSwitch();
    }

    void UpdateView()
    {
        // For a sprite-based camera, you might change the image sprite:
        if (viewImage != null && cameraViews.Count > 0)
        {
            var sr = cameraViews[currentIndex].GetComponentInChildren<SpriteRenderer>();
            if (sr != null) viewImage.sprite = sr.sprite;
        }
    }

    // Called by UI camera button
    public void SetViewIndex(int i)
    {
        if (i >= 0 && i < cameraViews.Count)
        {
            currentIndex = i;
            UpdateView();
            if (powerSystem) powerSystem.ConsumeForCameraSwitch();
        }
    }
}
