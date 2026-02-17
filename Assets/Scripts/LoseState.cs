using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Lose;
    
    [SerializeField] private TextMeshProUGUI _balanseText;
    [Space]
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _toMainMenuButton;
    [Space]
    [SerializeField] private GameObject _uiGO;

    public override void Init(GameController controller)
    {
        base.Init(controller);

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
        LaunchState();
    }
    public override void LaunchState()
    {
        _balanseText.text = SaveManager.GetInt(SaveManager.SaveKey.TempBalanse).ToString();
        _uiGO.SetActive(true);
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
}
