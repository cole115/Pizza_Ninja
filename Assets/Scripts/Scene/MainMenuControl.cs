using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControl : MonoBehaviour
{


    public void ChangeSceneBtn()
    {
        switch (this.gameObject.name)
        {
            case "StartBtn":
                GameStart();
                break;
            case "SettingBtn":
                OpenSetting();
                break;
            case "StoryBtn":
                OpenStory();
                break;
            case "QuitBtn":
                OnQuit();
                break;

        }
    }

    private void GameStart()
    {
        AudioManager.Instance.PlayButtonSound();

        SceneManager.LoadScene("StageSelect");
    }



    private void OpenSetting()
    {
        AudioManager.Instance.PlayButtonSound();

        GameObject settingUI = GameObject.Find("Canvas").transform.Find("UI_Setting(MainMenu)").gameObject;

        settingUI.SetActive(true);
    }

    private void OpenStory()
    {
        AudioManager.Instance.PlayButtonSound();
        GameObject story = GameObject.Find("Canvas").transform.Find("Story").gameObject;
        GameObject settingUI = GameObject.Find("Canvas").transform.Find("UI_Setting(MainMenu)").gameObject;

        settingUI.SetActive(false);
        story.SetActive(true);
    }



    private void OnQuit()
    {

        StartCoroutine(ButtonClickCoroutine());
    }

    IEnumerator ButtonClickCoroutine()
    {

        AudioManager.Instance.PlayButtonSound();

        yield return new WaitForSeconds(0.5f);


        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit(); 
        #endif
    }
}
