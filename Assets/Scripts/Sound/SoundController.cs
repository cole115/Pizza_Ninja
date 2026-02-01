using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundController : MonoBehaviour
{
    [SerializeField]
    private AudioMixer audioMixer;

    [SerializeField]
    Slider backgroundSlider;

    [SerializeField]
    Slider effectSlider;

    [SerializeField]
    Button cancelButton;

    GameObject pauseScreen;

    private void OnEnable()
    {
        ShowBgmVolume();
        ShowSfxVolume();

        backgroundSlider.onValueChanged.AddListener(SetBgmVolume);
        effectSlider.onValueChanged.AddListener(SetSfxVolume);

        cancelButton.onClick.AddListener(onCancelClicked);

        if (this.gameObject.name == "UI_Setting")
        {
            //Debug.Log(gameObject.name);
            pauseScreen = GameObject.Find("Canvas").transform.Find("UI_Pause").gameObject;
        }
        //else
            //Debug.Log("Not In UI_Setting");
            
    }

    private void ShowBgmVolume()
    {
        float volume;
        audioMixer.GetFloat("BGM",out volume);
        backgroundSlider.value = Mathf.Pow(10, volume / 20);
    }

    private void ShowSfxVolume()
    {
        float volume;
        audioMixer.GetFloat("SFX", out volume);
        effectSlider.value = Mathf.Pow(10, volume / 20);
    }

    public void SetBgmVolume(float volume)
    {
        audioMixer.SetFloat("BGM", Mathf.Log10(volume) * 20);
        AudioManager.Instance.currBgmVolume = volume;
    }

    public void SetSfxVolume(float volume)
    {
        audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
        AudioManager.Instance.currSfxVolume = volume;
    }

    private void onCancelClicked()
    {
        AudioManager.Instance.PlayButtonSound();

        gameObject.SetActive(false);
        if (this.gameObject.name == "UI_Setting")
        {
            pauseScreen.SetActive(true);
        }


    }

}
