using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Build;
using UnityEngine;

public class UI_Buttons : MonoBehaviour
{
    GameObject player;
    PlayerController controller;

    Animator[] buttonAnim = new Animator[4]; 


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        controller = player.GetComponent<PlayerController>();

        
    }



    public void LeftDown()
    {
        controller.inputLeft = true;
    }

    public void LeftUp()
    {
        controller.inputLeft = false;
    }


    public void RightDown()
    {
        controller.inputRight = true;
    }

    public void RightUp()
    {
        controller.inputRight = false;
    }

    public void AttackDown()
    {
        controller.inputAttack = true;
    }

    public void JumpDown()
    {
        controller.inputJump = true;
    }

    public void JumpUp()
    {
        controller.inputJump = false;
    }


    public void PauseClick()
    {
        AudioManager.Instance.PlayButtonSound();
        UIManager.Instance.ShowPause();
    }
}
