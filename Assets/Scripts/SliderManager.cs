using UnityEngine;
using UnityEngine.UI;

public class SliderManager : MonoBehaviour
{
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Slider musicSlider;

    // Always use the persistent singleton, never a scene copy that may get destroyed.
    private AudioManager Target => AudioManager.Instance;

    private void Start()
    {
        if (soundSlider == null || musicSlider == null)
        {
            Debug.LogError("SliderManager: assign both sliders in the Inspector.", this);
            return;
        }

        ConfigureSlider(soundSlider);
        ConfigureSlider(musicSlider);

        float sound = PlayerPrefs.GetFloat(AudioManager.SoundKey, 1f);
        float music = PlayerPrefs.GetFloat(AudioManager.MusicKey, 1f);

        // Set UI without firing events so nothing gets overwritten during load.
        soundSlider.SetValueWithoutNotify(sound);
        musicSlider.SetValueWithoutNotify(music);

        // Hooked up in code. Leave the Inspector "On Value Changed" lists EMPTY
        // or the methods will fire twice.
        soundSlider.onValueChanged.AddListener(OnSoundChanged);
        musicSlider.onValueChanged.AddListener(OnMusicChanged);

        ApplySound(sound);
        ApplyMusic(music);
    }

    private void OnDestroy()
    {
        if (soundSlider != null) soundSlider.onValueChanged.RemoveListener(OnSoundChanged);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
    }

    private static void ConfigureSlider(Slider slider)
    {
        slider.wholeNumbers = false;
        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    private void OnSoundChanged(float value)
    {
        PlayerPrefs.SetFloat(AudioManager.SoundKey, value);
        PlayerPrefs.Save();
        ApplySound(value);
    }

    private void OnMusicChanged(float value)
    {
        PlayerPrefs.SetFloat(AudioManager.MusicKey, value);
        PlayerPrefs.Save();
        ApplyMusic(value);
    }

    private void ApplySound(float value)
    {
        var am = Target;
        if (am == null)
        {
            Debug.LogWarning("SliderManager: no AudioManager.Instance found.", this);
            return;
        }
        am.SetEffectVolume(value);
    }

    private void ApplyMusic(float value)
    {
        var am = Target;
        if (am == null)
        {
            Debug.LogWarning("SliderManager: no AudioManager.Instance found.", this);
            return;
        }
        am.SetMusicVolume(value);
    }
}
