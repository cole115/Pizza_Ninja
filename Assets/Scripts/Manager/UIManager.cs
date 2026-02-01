using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject UM = new GameObject("UIManager");
                instance = UM.AddComponent<UIManager>();
                DontDestroyOnLoad(UM);
            }
            return instance;
        }

    }

    private void Awake()
    {
        // 싱글톤 인스턴스 설정
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 시에도 유지
        }
        else if (instance != this)
            Destroy(gameObject); // 이미 인스턴스가 존재하면 파괴


    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }



    public GameObject pauseUI;
    public GameObject healthUI;
    public GameObject buttonUI;

    GameObject mainCanvas;


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene Loaded: {scene.name}, Mode: {mode}");

        if (scene.name.StartsWith("Stage") && scene.name != "StageSelect")
        {
            //Debug.Log("Stage");
            FindUIElements();
        }
    }



    private void FindUIElements()
    {
        mainCanvas = GameObject.Find("Canvas");

        if (mainCanvas != null)
        {
            pauseUI = mainCanvas.transform.Find("UI_Pause").gameObject;
            healthUI = mainCanvas.transform.Find("UI_Health").gameObject;
            buttonUI = mainCanvas.transform.Find("UI_Buttons").gameObject;

            if (pauseUI == null)
                Debug.LogWarning("UIManager : UI_Pause not found");
            if (healthUI == null)
                Debug.LogWarning("UIManager : UI_Health not found");
            if (buttonUI == null)
                Debug.LogWarning("UIManager : UI_Buttons not found");

        }


    }




    public void ShowPause()
    {
        pauseUI.SetActive(true);
        buttonUI.SetActive(false);
        healthUI.SetActive(false);
        Time.timeScale = 0;
    }

    public void HidePause()
    {
        pauseUI.SetActive(false);
        buttonUI.SetActive(true);
        healthUI.SetActive(true);
        Time.timeScale = 1;
    }





}
