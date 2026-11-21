using UnityEngine;

public class AudioManager : MonoBehaviour
{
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
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (Instance != this) return; // bản trùng thì bỏ qua
        PlayBackGroundMusic();
    }

    public void PlayBackGroundMusic()
    {
        if (backgroundAudioSource == null || backGroundClip == null) return;
        if (backgroundAudioSource.isPlaying) return; // tránh phát lại từ đầu

        backgroundAudioSource.clip = backGroundClip;
        backgroundAudioSource.loop = true;
        backgroundAudioSource.Play();
    }

    public void PlayCoinSound() { PlayEffect(coinClip); }
    public void PlayJumpSound() { PlayEffect(jumpClip); }
    public void PlayDashSound() { PlayEffect(dashClip); }
    public void PlayhurtSound() { PlayEffect(hurtClip); }
    public void PlaydieSound() { PlayEffect(dieClip); }

    private void PlayEffect(AudioClip clip)
    {
        if (effectAudioSource != null && clip != null)
            effectAudioSource.PlayOneShot(clip);
    }
}