using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background_MainMenu : MonoBehaviour
{
    [SerializeField]
    private Sprite[] backgrounds = new Sprite[3];

    private SpriteRenderer spriteRen;

    private void Awake()
    {
        spriteRen = GetComponent<SpriteRenderer>();

        ChangeBackground();
        
    }


    private void ChangeBackground()
    {
        int BGVarients = Random.Range(0, 3);
        spriteRen.sprite = backgrounds[BGVarients];
    }    

}
