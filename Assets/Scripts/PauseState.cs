using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Pause;

    [SerializeField] private Button _continueButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _toMainMenuButton;
    [Space]
    [SerializeField] private GameObject _uiGO;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _continueButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.ContinueState(GameStateType.Game);
        }));
        _restartButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.Game);
        }));
        _toMainMenuButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.MainMenu);
        }));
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
}
