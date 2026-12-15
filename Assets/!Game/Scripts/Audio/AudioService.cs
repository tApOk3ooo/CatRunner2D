using UnityEngine;

public sealed class AudioService
{
    private readonly AudioSource _musicSource;
    private readonly AudioSource _sfxSource;

    public AudioService(GameObject host)
    {
        _musicSource = host.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = 0.45f;

        _sfxSource = host.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = 0.85f;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || _musicSource.clip == clip)
        {
            return;
        }

        _musicSource.clip = clip;
        _musicSource.Play();
    }

    public void PlaySfx(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        _sfxSource.PlayOneShot(clip);
    }
}
