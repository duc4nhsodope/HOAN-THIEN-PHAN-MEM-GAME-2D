using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        StartCoroutine(PlaySoundCoroutine(clip, volume));
    }

    IEnumerator PlaySoundCoroutine(AudioClip clip, float volume)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.Play();

        yield return new WaitForSeconds(clip.length * 2);

        Destroy(source);
    }
}
