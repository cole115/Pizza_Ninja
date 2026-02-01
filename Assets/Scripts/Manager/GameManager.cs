using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject GM = new GameObject("GameManager");
                instance = GM.AddComponent<GameManager>();
            }
            return instance;

        }
    }

    private void Awake()
    {
        // 싱글톤
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this) 
            Destroy(gameObject);


        gameData = DataSaver.LoadGameData(totalStages);
    }

    // 씬 로드
    public void LoadScene(string sceneName)     
    {
        SceneManager.LoadScene(sceneName);
    }



    public bool isInGame = false;
    public bool isStageClear = false;
    public bool isGameOver = false;
    public bool isStart = false;

    GameObject mainCanvas;


    // 체력
    public int playerHealth = 800;

    // 시간
    public float currentTime = 0;

    // 현재 스테이지
    public int currentStage = 1;

    // 저장 관련
    private const int totalStages = 10;     // 총 스테이지 수. 추후 변경 가능. 변경 시 저장 데이터를 삭제하고 할 것
    private GameData gameData;

    

    private void Start()
    {
        
        playerHealth = 800;
        currentTime = 0;


    }

    private void Update()
    {
        if (isStart) 
        {
            isStart = false;
            isGameOver = false;

            Time.timeScale = 1;

            currentTime = 0;
            playerHealth = 800;
            StartCoroutine(GameStartCoroutine());

        }

        if (isInGame)
        {
            currentTime += Time.deltaTime;
            //Debug.Log(currentTime);
        }

        if(isGameOver)
        {
            GameOver();
        }

        if(isStageClear)
        {
            StageClear();
        }
    }


    private bool isStarting = false;
    IEnumerator GameStartCoroutine()
    {
        if (isStarting)
            yield break;

        isStarting = true;

        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);        
        while (!operation.isDone)
        {
            
            yield return null;
        }
        isStarting = false;
    }




    public void ChangeHealth(int amount)
    {
        if (isGameOver)
            return;
        playerHealth += amount;

        if (playerHealth > 800)
            playerHealth = 800;

        if(playerHealth <=0 && !isGameOver)
        {
            isGameOver = true;
        }
    }



    // 씬 이름 혹은 스테이지 셀렉 시의 버튼이름에서 스테이지 번호를 추출
    public int GetStageNumber(string name)
    {
        return int.Parse(Regex.Match(name, @"\d+$").Value);
        
    }






    //-------------게임 오버시--------------//

    public void GameOver()
    {
        mainCanvas = GameObject.Find("Canvas");

        GameObject gameOverUI = mainCanvas.transform.Find("GameOver").gameObject;
        UIManager.Instance.buttonUI.SetActive(false);


        Time.timeScale = 0;
        gameOverUI.SetActive(true);
    }




    //-------------게임 클리어시--------------//

    public int clearStar; // 현재 별 개수를 알기 위한 int
    public StageCondition stageConditions;

    public void StageClear()
    {
        mainCanvas = GameObject.Find("Canvas");

        GameObject stageClearUI = mainCanvas.transform.Find("StageClear").gameObject;
        UIManager.Instance.buttonUI.SetActive(false);
        UIManager.Instance.healthUI.SetActive(false);

        clearStar = GiveStar();


        Time.timeScale = 0;
        stageClearUI.SetActive(true);
    }




    // 이걸 게임 클리어시 실행 시 클리어 조건을 달성한 만큼의 별을 json파일에 저장
    public int GiveStar()       
    {
        int stars = CheckStarCon(currentTime, playerHealth);
        //Debug.Log($"current time :{currentTime}");
        //Debug.Log($"player health :{playerHealth}");

        ApplyMoreStars(currentStage, stars);

        return stars;
    }


    public void ApplyMoreStars(int stage, int stars)
    {
        int previousStars = gameData.stages[stage - 1].stars;
        int newStars = Mathf.Max(previousStars, stars);
        UpdateStageData(stage, newStars);
    }


    // 별 조건 몇개 달성했는지를 실행 시점에 확인, int로 return
    public int CheckStarCon(float clearTime, int clearHealth)
    {
        
        StageClearCondition currentCondition = stageConditions.conditions[currentStage - 1];
        int starCount = 0;

        // 스테이지 클리어시 하나
        starCount++;

        // 제한시간 안에 도착하면 하나
        if(clearTime <= currentCondition.timeLimit)
        {
            starCount++;
            //Debug.Log("time OK");
        }

        // 체력이 일정 이상이면 하나f
        if (clearHealth >= currentCondition.minHealth)
        {
            starCount++;
            //Debug.Log("HP OK");
        }

        return starCount;
    }


    private void UpdateStageData(int stage, int stars)
    {
        if (stars < 0 || stars >= 4)
        {
            Debug.LogError("Invalid star number");
            return;
        }
        if (stage > 0 && stage <= totalStages)
        {
            gameData.stages[stage - 1].stars = stars;
            DataSaver.SaveGameData(gameData);
            Debug.Log($"Stage {stage} updated with {stars} stars");
        }
        else
        {
            Debug.LogError("Invalid stage number");
        }
    }

    public int GetStarData(int stage)
    {


        if(stage>0 && stage<= totalStages)
        {
            return gameData.stages[stage - 1].stars;
        }
        else
        {
            Debug.LogError("Invalis stage number");
            return 0;
        }
    }

}
