using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioClip truckSound;
    public AudioClip collectSound;
    public AudioClip backgroundSound;

    private AudioSource bgSource;
    private AudioSource fxSource;

    void Awake()
    {
        Instance = this;

        // Two audio sources — one for background, one for effects
        bgSource = gameObject.AddComponent<AudioSource>();
        fxSource = gameObject.AddComponent<AudioSource>();

        bgSource.loop = true;
        bgSource.volume = 0.3f;

        fxSource.loop = false;
        fxSource.volume = 0.8f;
    }

    void Start()
    {
        if (backgroundSound != null)
        {
            bgSource.clip = backgroundSound;
            bgSource.Play();
        }
    }

    public void PlayCollectSound()
    {
        if (collectSound != null)
            fxSource.PlayOneShot(collectSound);
    }

    public void PlayTruckSound()
    {
        if (truckSound != null)
            fxSource.PlayOneShot(truckSound);
    }
}