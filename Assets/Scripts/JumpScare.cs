using UnityEngine;

// Attach to JumpScarePanel (full-screen UI Image) for simple show/hide
public class JumpScare : MonoBehaviour
{
    public AudioSource scareSfx;

    public void Play()
    {
        gameObject.SetActive(true);
        if (scareSfx) scareSfx.Play();
        Invoke(nameof(Hide), 2f);
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
}
