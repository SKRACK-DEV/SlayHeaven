using System;
using UnityEngine;
using Yarn.Unity;
public class AudioController : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        dialogueRunner.AddCommandHandler<string>("music", PlayMusic); //odpala muzykę
        dialogueRunner.AddCommandHandler("stopmusic", StopMusic); //zatrzymuje muzyke
        dialogueRunner.AddCommandHandler<string>("sfx", PlaySfx); //sfxy np gaspy jakieś efekty dzwiękowe itp
    }

    private void PlayMusic(string name)
    {
        AudioClip clip = Resources.Load<AudioClip>("Music/" + name);
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    private void StopMusic()
    {
        musicSource.Stop();
    }

    private void PlaySfx(string name)
    {
        AudioClip clip = Resources.Load<AudioClip>("SFX/" + name);
        if (clip == null) return;
        sfxSource.clip = clip;
    }
}
