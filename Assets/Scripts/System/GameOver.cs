using UnityEngine;

public class GameOver : MonoBehaviour
{
    private void OnEnable()
    {
        AudioManager.Instance.StopBgm();
        GameManager.Instance.isGameOver = false;        // true는 GameManager에 있으므로 다시 false 로
        GameManager.Instance.isInGame = false;
    }



    //public void OnContinue()
    //{
    //    AudioManager.Instance.PlayButtonSound();
    //    //UIManager.Instance.HidePause();

    //    // 이어하기 지점 설정해야함
    //    // 시간 관계상 구현 안함
    //}



    public void OnRestart()
    {
        AudioManager.Instance.PlayButtonSound();

        StartCoroutine(AudioManager.Instance.LoopBgm());
        GameManager.Instance.isStart = true;
        GameManager.Instance.isInGame = true;
        gameObject.SetActive(false);

    }


    public void OnStageSelect()
    {
        AudioManager.Instance.PlayButtonSound();

        
        Time.timeScale = 1;
        GameManager.Instance.LoadScene("StageSelect");
    }

}
