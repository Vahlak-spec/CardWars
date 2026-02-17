using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuState : GameStateBase
{
    public override GameStateType StateType => GameStateType.MainMenu;

    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Image _nextCartFill;
    [SerializeField] private Button _tryOpenNextCartButton;
    [SerializeField] private TextMeshProUGUI _balanseText;
    [Space]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _tuttorialButton;

    public override void Init(GameController controller)
    {
        base.Init(controller);
        _uiGO.SetActive(false);
        _playButton.onClick.AddListener(InfinityPlayButtonClick);
        _settingsButton.onClick.AddListener(SettingsButtonClick);
        _tryOpenNextCartButton.onClick.AddListener(OpenNewCartClick);
        _tuttorialButton.onClick.AddListener(() => _controller.LaunchState(GameStateType.Tuttorial));
    }
    public override void ContinState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        int balanse = SaveManager.GetInt(SaveManager.SaveKey.Balanse);

        _balanseText.text = balanse.ToString();
        _uiGO.SetActive(true);

        _nextCartFill.fillAmount = (float)balanse / (float)SpecialCardOpenManager.GetPriceOfNextCart();
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }

    private void InfinityPlayButtonClick()
    {
        _controller.LaunchState(GameStateType.Game);
    }
    private void SettingsButtonClick()
    {
        _controller.LaunchState(GameStateType.Settings);
    }
    private void OpenNewCartClick()
    {
        if (SpecialCardOpenManager.TryOpenNextcart())
        {
            int balanse = SaveManager.GetInt(SaveManager.SaveKey.Balanse);
            _balanseText.text = balanse.ToString();
            _nextCartFill.fillAmount = balanse / SpecialCardOpenManager.GetPriceOfNextCart();
        }

        _controller.LaunchState(GameStateType.CartWiki);
    }
}
