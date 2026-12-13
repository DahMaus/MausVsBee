using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class music: MonoBehaviour
{
    public AudioClip song1;
    public AudioClip song2;

    private static music instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        source.loop = false;
        StartCoroutine(PlayMusic(source));
    }

    IEnumerator PlayMusic(AudioSource source)
    {
        AudioClip[] songs = { song1, song2 };

        while (true)
        {
            foreach (AudioClip song in songs)
            {
                source.clip = song;
                source.Play();
                yield return new WaitWhile(() => source.isPlaying);
            }
        }
    }
}