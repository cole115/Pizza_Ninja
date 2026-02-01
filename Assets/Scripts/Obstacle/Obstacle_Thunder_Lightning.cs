using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle_Thunder_Lightning : MonoBehaviour
{
    public AudioSource thunder_1;
    public AudioSource thunder_2;
    public AudioSource thunder_3;

    private AudioSource currentAudio;

    private void OnEnable()
    {
        int randomNumber = Random.Range(0, 3);
        switch(randomNumber)
        {
            case 0: thunder_1.Play();
                currentAudio = thunder_1;
                Debug.Log("thunder1");
                break;
            case 1: thunder_2.Play();
                currentAudio = thunder_2;
                Debug.Log("thunder2");
                break;
            case 2: thunder_3.Play();
                currentAudio = thunder_3;
                Debug.Log("thunder3");
                break;
        }
    }


    private void OnBecameInvisible()
    {
        currentAudio.Stop();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                GameManager.Instance.ChangeHealth(-100);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                GameManager.Instance.ChangeHealth(-100);
            }
        }
    }
}
