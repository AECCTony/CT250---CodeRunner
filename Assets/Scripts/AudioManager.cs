using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public const string MusicKey = "MusicVolume";
    public const string SoundKey = "SoundVolume";

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource backgroundAudioSource;
    [SerializeField] private AudioSource effectAudioSource;

    [SerializeField] private AudioClip backGroundClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip dieClip;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // A duplicate that is about to be destroyed must not do anything.
        if (Instance != this) return;

        if (backgroundAudioSource == null || effectAudioSource == null)
        {
            Debug.LogError("AudioManager: assign both AudioSources in the Inspector.", this);
            return;
        }

        if (backgroundAudioSource == effectAudioSource)
        {
            Debug.LogWarning("AudioManager: background and effect use the same AudioSource, so their volumes can't be separate.", this);
        }

        // Apply saved volumes at game start, whichever scene it begins in.
        SetMusicVolume(PlayerPrefs.GetFloat(MusicKey, 1f));
        SetEffectVolume(PlayerPrefs.GetFloat(SoundKey, 1f));

        PlayBackGroundMusic();
    }

    public void PlayBackGroundMusic()
    {
        if (backgroundAudioSource == null || backGroundClip == null) return;

        backgroundAudioSource.clip = backGroundClip;
        backgroundAudioSource.loop = true;
        backgroundAudioSource.Play();
    }

    public void PlayCoinSound()
    {
        if (effectAudioSource != null && coinClip != null)
            effectAudioSource.PlayOneShot(coinClip);
    }

    public void PlayJumpSound()
    {
        if (effectAudioSource != null && jumpClip != null)
            effectAudioSource.PlayOneShot(jumpClip);
    }
    public void PlayDashSound()
    {
        if (effectAudioSource != null && dashClip != null)
            effectAudioSource.PlayOneShot(dashClip);
    }
    public void PlayHurtSound()
    {
        if (effectAudioSource != null && hurtClip != null)
            effectAudioSource.PlayOneShot(hurtClip);
    }
    public void PlayDieSound()
    {
        if (effectAudioSource != null && dieClip != null)
            effectAudioSource.PlayOneShot(dieClip);
    }
    public void SetMusicVolume(float volume)
    {
        if (backgroundAudioSource != null)
            backgroundAudioSource.volume = Mathf.Clamp01(volume);
    }

    public void SetEffectVolume(float volume)
    {
        if (effectAudioSource != null)
            effectAudioSource.volume = Mathf.Clamp01(volume);
    }
}
