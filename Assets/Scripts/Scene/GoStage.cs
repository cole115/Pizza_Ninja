using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GoStage : MonoBehaviour
{
    Button[] buttons;



    private void Awake()
    {
        buttons = GetComponentsInChildren<Button>();

    }

    private void Start()
    {
        ButtonsToListener();
    }


    private void ButtonsToListener()
    {

        for (int i = 0; i < buttons.Length; i++)
        {
            int temp = i;
            buttons[temp].onClick.AddListener(() => GoToStage(buttons[temp]));
        }
    }

    // 스테이지 이동 시 초기화
    private void GoToStage(Button button)
    {
        AudioManager.Instance.PlayButtonSound();
        string buttonName = button.gameObject.name;


        GameManager.Instance.playerHealth = 800;
        GameManager.Instance.currentTime = 0;
        GameManager.Instance.isInGame = true;


        int stageNumber = GameManager.Instance.GetStageNumber(buttonName);
        GameManager.Instance.currentStage = stageNumber;
        GameManager.Instance.LoadScene(buttonName);
        
    }


    private void ShowStars()
    {

    }

}
