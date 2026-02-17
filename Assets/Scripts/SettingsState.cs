using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Settings;

    [SerializeField] private Button _toMainMenuButton;
    [Space]
    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Slider _soundsSlider;
    [SerializeField] private Slider _musicSlider;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _toMainMenuButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.MainMenu);
        }));

        _soundsSlider.onValueChanged.AddListener(delegate { OnSoundSliderVChanged(); });
        _musicSlider.onValueChanged.AddListener(delegate { OnMusicSliderVChanged(); });

        _soundsSlider.value = SaveManager.GetFloat(SaveManager.SaveKey.SoundFalue);
        _musicSlider.value = SaveManager.GetFloat(SaveManager.SaveKey.MusicValue);

        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, _soundsSlider.value);
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, _musicSlider.value);

    }
    private void OnSoundSliderVChanged()
    {
        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, _soundsSlider.value);
    }
    private void OnMusicSliderVChanged()
    {
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, _musicSlider.value);
    }
    public override void ContinState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
    private void OnDisable()
    {
        SaveManager.SaveFloat(SaveManager.SaveKey.SoundFalue, _soundsSlider.value);
        SaveManager.SaveFloat(SaveManager.SaveKey.MusicValue, _musicSlider.value);
    }
}
