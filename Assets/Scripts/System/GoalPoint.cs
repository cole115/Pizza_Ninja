using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalPoint : MonoBehaviour
{


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!GameManager.Instance.isGameOver)
        {
            if(collision.gameObject.CompareTag("Player"))
            {
                GameManager.Instance.isStageClear = true;
            }
        }

    }
}
