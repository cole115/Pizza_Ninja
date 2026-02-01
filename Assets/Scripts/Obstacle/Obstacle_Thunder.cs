using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle_Thunder : MonoBehaviour
{
    GameObject lightning;
    float thunderCool = 3.0f;
    bool thunderActive = false;

    private void Awake()
    {
        lightning = transform.GetChild(0).gameObject;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
    }


    private void OnBecameVisible()
    {
        if(!thunderActive)
        StartCoroutine(lightningCoroutine());
    }

    private void OnBecameInvisible()
    {
        //thunderActive = false;
        Debug.Log("Stop");
        StopCoroutine(lightningCoroutine());
    }


    IEnumerator lightningCoroutine()
    {
        while (true)
        {
            thunderActive = true;
            yield return new WaitForSeconds(thunderCool);
            if (thunderActive == false)
                break;
            lightning.SetActive(true);
            
            yield return new WaitForSeconds(1);
            lightning.SetActive(false);
            if (thunderActive == false)
                break;
        }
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

}
