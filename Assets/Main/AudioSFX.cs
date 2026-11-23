using UnityEngine;

[AddComponentMenu("")]
public class ActorAudio : MonoBehaviour
{
    public static ActorAudio Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    public void PlaySound(AudioSource source, AudioClip clip)
    {
        if (clip == null || source == null)
            return;

        source.PlayOneShot(clip);
    }

    public void PlayLoopSound(AudioSource source, AudioClip clip)
    {
        if (clip != null && source != null)
        {
            source.clip = clip;
            source.loop = true;
            source.PlayDelayed(1f);
        }

    }

    public void StopSound(AudioSource source, AudioClip clip)
    {
        if (clip != null && source != null)
        {
            source.loop = false;
            source.Stop();
        }

    }
}