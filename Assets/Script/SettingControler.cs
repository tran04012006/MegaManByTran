using UnityEngine;
using UnityEngine.UI;

public class SettingControler : MonoBehaviour
{
    [SerializeField] private Slider masterVolumeSlider;
    public Slider volumeSlider;
    public Slider volumeSliderSPX;
    public Toggle muteToggle;

    private void Start()
    {
        RefreshControls();
        masterVolumeSlider?.onValueChanged.AddListener(OnMasterVolumeChanged);
        volumeSlider?.onValueChanged.AddListener(OnMusicVolumeChanged);
        volumeSliderSPX?.onValueChanged.AddListener(OnSFXVolumeChanged);
        muteToggle?.onValueChanged.AddListener(OnMuteChanged);
    }

    private void RefreshControls()
    {
        SoundManager sound = SoundManager.Instance;
        if (sound == null)
            return;

        SetSlider(masterVolumeSlider, sound.MasterVolume);
        SetSlider(volumeSlider, sound.MusicVolume);
        SetSlider(volumeSliderSPX, sound.SFXVolume);
        muteToggle?.SetIsOnWithoutNotify(sound.IsMuted);
    }

    private static void SetSlider(Slider slider, float value)
    {
        if (slider == null)
            return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.SetValueWithoutNotify(value);
    }

    private void OnMasterVolumeChanged(float value) => SoundManager.Instance?.SetMasterVolume(value);
    private void OnMusicVolumeChanged(float value) => SoundManager.Instance?.SetMusicVolume(value);
    private void OnSFXVolumeChanged(float value) => SoundManager.Instance?.SetSFXVolume(value);
    private void OnMuteChanged(bool value) => SoundManager.Instance?.SetMute(value);

    public void Save()
    {
        SoundManager.Instance?.SaveAudioSettings();
        SoundManager.Instance?.PlayButtonClick();
    }

    public void ResetSettings()
    {
        SoundManager.Instance?.ResetAudioSettings();
        SoundManager.Instance?.PlayButtonClick();
        RefreshControls();
    }

    public void Back()
    {
        Save();
        SceneLoader.Load(SceneNames.MainMenu);
    }

    private void OnDestroy()
    {
        masterVolumeSlider?.onValueChanged.RemoveListener(OnMasterVolumeChanged);
        volumeSlider?.onValueChanged.RemoveListener(OnMusicVolumeChanged);
        volumeSliderSPX?.onValueChanged.RemoveListener(OnSFXVolumeChanged);
        muteToggle?.onValueChanged.RemoveListener(OnMuteChanged);
    }
}
