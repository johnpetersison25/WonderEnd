using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    private void OnEnable()
    {
        // When this slider becomes active, try to hook itself to AudioManager
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.HookSceneSlider();
        }
    }
}
