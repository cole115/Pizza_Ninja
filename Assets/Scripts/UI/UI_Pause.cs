using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Pause : MonoBehaviour
{
    [SerializeField]
    GameObject CTText;

    TextMeshProUGUI currentTime;

    [SerializeField]
    GameObject TAText;
    TextMeshProUGUI timeAttack;

    //----------------------------//

    [SerializeField]
    Image remainPizza;

    //---------------------------//

    [SerializeField]
    Image challangePizza;


    //---------------------------//
    [SerializeField]
    Sprite[] healthSprite = new Sprite[8];


    public StageCondition stageCondition;

    GameObject UI_Setting;
    int currentStage =1;


    private void OnEnable()
    {
        currentStage = GameManager.Instance.currentStage;   // currentStage는 스테이지 선택창에서 스테이지를 골라야 바뀐다는 점 주의. 게임매니저 인스펙터에서 바꿀 수도 있음

        currentTime = CTText.GetComponent<TextMeshProUGUI>();
        CurrentTime();

        timeAttack = TAText.GetComponent<TextMeshProUGUI>();
        TimeAttack();

        RemainPizza();

        Challange();

        // 환경설정
        UI_Setting = GameObject.Find("Canvas").transform.Find("UI_Setting").gameObject;

        currentStage = GameManager.Instance.currentStage;
        
    }




    public void CurrentTime()
    {
        float min;
        float sec;

        min = GameManager.Instance.currentTime / 60f;
        sec = GameManager.Instance.currentTime % 60f;

        //Debug.Log(min);
        //Debug.Log(sec);


        currentTime.text = string.Format("{0:D2}:{1:D2}", (int)min, (int)sec);
    }


    
    public void TimeAttack()
    {
        StageClearCondition currentCondition = stageCondition.conditions[currentStage - 1];

        float min;
        float sec;


        min = currentCondition.timeLimit / 60f;
        sec = currentCondition.timeLimit % 60f;
        timeAttack.text = string.Format("{0:D2}:{1:D2}", (int)min, (int)sec);
    }

    public void RemainPizza()
    {
        int health = GameManager.Instance.playerHealth;
        if (health > 0)
        {
            remainPizza.sprite = healthSprite[health / 100 - 1];
        }
    }




    public void Challange()
    {

        StageClearCondition currentCondition = stageCondition.conditions[currentStage - 1];

        int healthCondition = (int)currentCondition.minHealth;

        challangePizza.sprite = healthSprite[healthCondition / 100 - 1];
    }


//-------------------------Buttons--------------------------------//



    public void OnContinue()
    {
        AudioManager.Instance.PlayButtonSound();
        UIManager.Instance.HidePause();
    }
    

    public void OnRestart()
    {
        AudioManager.Instance.PlayButtonSound();
        UIManager.Instance.HidePause();
        GameManager.Instance.isStart = true;
        
    }

    public void OnSetting()
    {
        AudioManager.Instance.PlayButtonSound();
        gameObject.SetActive(false);
        UI_Setting.SetActive(true);
    }

    public void OnStageSelect()
    {
        Time.timeScale = 1;
        AudioManager.Instance.PlayButtonSound();
        GameManager.Instance.LoadScene("StageSelect");
    }



}
