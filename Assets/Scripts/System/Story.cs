using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Story : MonoBehaviour
{

    [SerializeField]
    Button cancelButton;


    private void OnEnable()
    {
        cancelButton.onClick.AddListener(onCancelClicked);
    }



    private void onCancelClicked()
    {
        AudioManager.Instance.PlayButtonSound();

        gameObject.SetActive(false);


    }
}
