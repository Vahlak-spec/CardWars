using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpecialCardWikiState : GameStateBase
{
    public override GameStateType StateType => GameStateType.CartWiki;

    [SerializeField] private CartWikiData[] _cartWikiDatas;
    [SerializeField] private GameObject _uiGO;
    [SerializeField] private Button _backToMainMenu;
    public override void Init(GameController controller)
    {
        base.Init(controller);
        _backToMainMenu.onClick.AddListener(() =>
        {
            _controller.LaunchState(GameStateType.MainMenu);
        });
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);

        foreach (var item in _cartWikiDatas)
            item.OnLaunch();
    }
    public override void ContinState()
    {
        LaunchState();
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
    [System.Serializable]
    private class CartWikiData
    {
        [SerializeField] private SaveManager.SaveKey _key;
        [SerializeField] private GameObject _fade;
        [SerializeField] private GameObject _nextGO;
        public void OnLaunch()
        {
            _fade.gameObject.SetActive(!SaveManager.GetBool(_key));

            if (SpecialCardOpenManager.GetNextKey() == _key)
                _nextGO.SetActive(true);
            else
                _nextGO.SetActive(false);
        }
    }
}
