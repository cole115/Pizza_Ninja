using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMainMenu : MonoBehaviour
{
    public void BackBtn()
    {
        StartCoroutine(MainMenuCoroutine());
    }


    IEnumerator MainMenuCoroutine()
    {
        AudioManager.Instance.PlayButtonSound();
        yield return SceneManager.LoadSceneAsync("MainMenu");
    }
}
