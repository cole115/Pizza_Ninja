using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StageSelectStars : MonoBehaviour
{
    [SerializeField]
    GameObject[] starObjects = new GameObject[3];

    string stageName;
    public int stageNumber;
    public int stars;

    private void Start()
    {
        stageName = gameObject.name;
        stageNumber = int.Parse(stageName.Replace("Stage_", ""));

        int stars = GameManager.Instance.GetStarData(stageNumber);

        ShowStars(stars);
    }

    private void ShowStars(int shownStars)
    {
        for (int i = 0; i < shownStars; i++)
        {
            starObjects[i].SetActive(true);
        }
    }
}
