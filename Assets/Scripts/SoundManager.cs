using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public bool Sound = true;

    public void PlaySound(AudioSource PlayingSource)
    {
        if (!Sound) return;
        PlayingSource.Play();
    }

    public void SoundUpdate(bool B)
    {
        Sound = B;
       // GetAllAudioSources();
    }

    //void GetAllAudioSources()
    //{
    //    AudioSource[] AllSources = FindObjectsOfType<AudioSource>(true);
    //    foreach (var A_S in AllSources)
    //    {
    //        if (BGMSource == A_S) continue;
    //        A_S.mute = !Sound;
    //    }
    //}

}
