using UnityEngine;

public class StageClearMenu : MonoBehaviour
{
    [SerializeField]
    GameObject[] stars = new GameObject[3];

    public ReviewText reviewTextScript;

    int clearStars;

    private void OnEnable()
    {
        clearStars = GameManager.Instance.clearStar;
        ShowStar();

        Debug.Log($"clearStars : {clearStars}");
        reviewTextScript.gameObject.SetActive(true);
        
        if(GameManager.Instance.currentTime>=1.0f)
        {
            reviewTextScript.ShowReviews(clearStars);
        }
    }


    private void ShowStar()
    {

        for(int i = 0; i < clearStars; i++) 
        {
            stars[i].SetActive(true);
        }


    }








    //---------------------------------------------------------//
    public void OnRestart()
    {
        AudioManager.Instance.PlayButtonSound();

        StartCoroutine(AudioManager.Instance.LoopBgm());
        GameManager.Instance.isStart = true;

        gameObject.SetActive(false);

    }


    public void OnStageSelect()
    {
        AudioManager.Instance.PlayButtonSound();

        Time.timeScale = 1;
        GameManager.Instance.LoadScene("StageSelect");
    }


}
