using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Tuttorial;

    [SerializeField] private GameObject _uiGO;
    [SerializeField] private Button _backButton;


    public override void Init(GameController controller)
    {
        base.Init(controller);
        _backButton.onClick.AddListener(() => 
        {
            _controller.LaunchState(GameStateType.MainMenu);
        });
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);
    }
    public override void ContinState()
    {
        LaunchState();
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
}
