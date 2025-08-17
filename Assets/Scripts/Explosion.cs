using UnityEngine;

public class Explosion : MonoBehaviour
{
    [Header("Effect")]
    [SerializeField] ParticleSystem Particles;

    [Header("Sounds")]
    [SerializeField] AudioSource MySource;
    [SerializeField] AudioClip SoundFile;

    public void PlayExplosion(Color StartColor)
    {
        PlaySound();
        ParticleSystem.MainModule main= Particles.main;
        main.startColor = StartColor;
        Particles.Play();
    }
    void PlaySound()
    {
        MySource.clip = SoundFile;
        SoundManager.Instance.PlaySound(MySource);
    }
}
