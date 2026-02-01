using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item_PizzaSlice : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!GameManager.Instance.isGameOver)
        {
            if(collision.gameObject.CompareTag("Player"))
            {
                GameManager.Instance.ChangeHealth(200);
                Destroy(transform.parent.gameObject);
            }



        }
    }


}
