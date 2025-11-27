using System;
using Mono.CSharp;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button LoadGameButton;
    [SerializeField] private Button NewGameButton;
    [SerializeField] private LoadGameUI LoadGameUIObject;
    [SerializeField] private NewGameUI NewGameUIObject;

    private void Start()
    {
        LoadGameButton.onClick.AddListener(() => LoadGameUIObject.Show());
        NewGameButton.onClick.AddListener(() => NewGameUIObject.Show());
    }

}
