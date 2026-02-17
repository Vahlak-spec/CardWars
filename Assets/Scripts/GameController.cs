using System;
using UnityEngine;
using UnityEngine.Audio;
using System.Threading.Tasks;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameStateBase[] _states;
    [SerializeField] private GameStateType _startstate;
    [Space]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _soundsGroup;
    [SerializeField] private AudioMixerGroup _musicGroup;

    public void Start()
    {
        SoundsManager.InitPool(_soundsGroup, _musicGroup, _audioMixer);
        SoundsManager.PlayMusic("GameMusic");
        foreach (var item in _states)
        {
            item.Init(this);
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == _startstate).LaunchState();
    }

    public void LaunchState(GameStateType state)
    {
        foreach (var item in _states)
        {
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == state).LaunchState();
    }
    public void ContinueState(GameStateType state)
    {
        foreach (var item in _states)
        {
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == state).ContinState();
    }
}
