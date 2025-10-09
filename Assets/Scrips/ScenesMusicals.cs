using UnityEngine;

public class ScenesMusicals : MonoBehaviour
{
    public AudioClip music;
    public AudioSource musicSource;

    void Start()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entro ");
            if (musicSource != null && !musicSource.isPlaying)
            {
                musicSource.Pause();
                musicSource.clip = music;
                musicSource.Play();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") )
        {
            Debug.Log("Player salio ");
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }
    }
}
