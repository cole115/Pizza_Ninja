using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle_Fence : MonoBehaviour
{
    float attackCool = 0.5f;
    bool attacked;

    private void Update()
    {
        if(attacked)
        {
            attackCool-= Time.deltaTime;
            if (attackCool <= 0)
            {
                attacked = false;
                attackCool = 0.5f;
            }

        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!GameManager.Instance.isGameOver)
        {
            if(collision.gameObject.CompareTag("Player") && !attacked)
            {
                GameManager.Instance.ChangeHealth(-100);
                attacked = true;
            }
        }

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!GameManager.Instance.isGameOver)
        {
            if (collision.gameObject.CompareTag("Player") && !attacked)
            {
                GameManager.Instance.ChangeHealth(-100);
                attacked = true;
            }
        }
    }

    

}
