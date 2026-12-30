using UnityEngine;

[DisallowMultipleComponent]
public sealed class GameAudio : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip gameTheme;

    [Header("Sound effects")]
    [SerializeField] private AudioClip potterySmash;
    [SerializeField] private AudioClip champagneSmash;
    [SerializeField] private AudioClip brickThud;
    [SerializeField] private AudioClip negativeItemHit;
    [SerializeField] private AudioClip positiveItemCollect;
    [SerializeField] private AudioClip champagneCollect;
    [SerializeField] private AudioClip trampolineBounce;

    public AudioClip LastPlayedSfx { get; private set; }

    public void PlayTheme()
    {
        if (musicSource == null || gameTheme == null) return;
        musicSource.Stop();
        musicSource.clip = gameTheme;
        musicSource.time = 0f;
        musicSource.Play();
    }

    public void StopTheme()
    {
        if (musicSource != null) musicSource.Stop();
    }

    public void PlayPotterySmash() => PlaySfx(potterySmash);
    public void PlayChampagneSmash() => PlaySfx(champagneSmash);
    public void PlayBrickThud() => PlaySfx(brickThud);
    public void PlayNegativeItemHit() => PlaySfx(negativeItemHit);
    public void PlayPositiveItemCollect() => PlaySfx(positiveItemCollect);
    public void PlayChampagneCollect() => PlaySfx(champagneCollect);
    public void PlayTrampolineBounce() => PlaySfx(trampolineBounce);

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        LastPlayedSfx = clip;
        sfxSource.PlayOneShot(clip);
    }
}
