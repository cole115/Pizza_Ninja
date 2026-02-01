using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageClear : MonoBehaviour
{

    [SerializeField]
    Animator clearAnim;

    [SerializeField]
    GameObject backGround;

    [SerializeField]
    AudioSource clear2;


    private void OnEnable()
    {
        AudioManager.Instance.StopBgm();

        GameManager.Instance.isStageClear = false;      // true는 골포인트에 있으므로 다시 false 로

        
    }



    private void PlayClear2()
    {
        clear2.Play();
    }
    


}
