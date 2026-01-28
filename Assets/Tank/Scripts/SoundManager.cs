using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip[] soundEffects; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayRandomSoundAt(Vector3 position, float volume = 1f)
    {
        if (soundEffects == null || soundEffects.Length == 0) return;

        int i = Random.Range(0, soundEffects.Length);
        AudioSource.PlayClipAtPoint(soundEffects[i], position, volume);
    }

}
