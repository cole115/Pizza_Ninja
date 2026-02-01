using System;
using System.IO;
using UnityEngine;

[System.Serializable]
public class StageData      
{
    public int stage;
    public int stars;

    public StageData(int stage, int stars)
    {
        this.stage = stage;
        this.stars = stars;
    }
}



[System.Serializable]
public class GameData
{
    public StageData[] stages;

    public GameData(int totalStages)
    {
        stages = new StageData[totalStages];
        for(int i= 0; i < totalStages; i++)
        {
            stages[i] = new StageData(i + 1, 0);
        
        }
    }

}



public class DataSaver      // 저장, 로드 관리 클래스
{
    // 파일 저장 경로 
    private static string GetFilePath()
    {
        string exeDirectory = Directory.GetParent(Application.dataPath).FullName;
        return Path.Combine(exeDirectory, "GameData.json");
    }

    // 파일 저장

    public static void SaveGameData(GameData gameData)
    {


        string filePath = GetFilePath();
        string json = JsonUtility.ToJson(gameData, true);

        try
        {
            File.WriteAllText(filePath, json);
            Debug.Log($"Game data saved to {filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save game data to {filePath}: {e.Message}");
        }
    }



    // 파일 로드
    public static GameData LoadGameData(int totalStages)
    {
        string filePath = GetFilePath();

        if(File.Exists(filePath)) 
        {
            try
            {
                string json = File.ReadAllText(filePath);
                GameData gameData = JsonUtility.FromJson<GameData>(json);
                Debug.Log($"Game data loaded successfully from {filePath}");
                return gameData;
            }
            catch(Exception e) 
            { 
                Debug.LogError($"Failed to load game data from {filePath}: {e.Message}");
            }
        }

        else
        {
            GameData gameData = new GameData(totalStages);
            SaveGameData(gameData);
            Debug.Log($"No existing game data found. Created new game data at {filePath}");
            return gameData;
        }

        // 오류 발생시
        return new GameData(totalStages);
    }

}
