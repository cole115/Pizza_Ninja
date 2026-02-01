using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Health   : MonoBehaviour
{
    public Image healthImage;

    
    public Sprite[] healthSprite = new Sprite[8];

    private void Awake()
    {
        healthImage = GetComponent<Image>();
    }

    private void Start()
    {
        healthImage.sprite = healthSprite[0];
    }

    private void Update()
    {
        HealthUpdate();
        
    }


    private void HealthUpdate()
    {

        int health = GameManager.Instance.playerHealth;
        if(health > 0) 
        {
            healthImage.sprite = healthSprite[health/100 - 1];
        }
        else
        {
            healthImage.enabled = false;
        }
        
    }
}
