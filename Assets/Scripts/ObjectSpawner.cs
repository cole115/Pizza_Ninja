using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectSpawner : MonoBehaviour
{
    //[SerializeField]
    //GameObject player;
    //Vector2 player_pos;
    //[SerializeField]
    //GameObject enemy_m;
    //Vector2 enemy_m_pos;
    //[SerializeField]
    //GameObject enemy_r;
    //Vector2 enemy_r_pos;
    //[SerializeField]
    //GameObject enemy_t;
    //Vector2 enemy_t_pos;

    //Camera mainCamera;

    //public Vector2 cameraLeft;
    //Vector2 cameraRight;

    private void Awake()
    {
        //player_pos = player.transform.position;
        //enemy_m_pos = enemy_m.transform.position;
        //enemy_r_pos = enemy_r.transform.position;
        //enemy_t_pos = enemy_t.transform.position;
        
        
        
    }




    private void Update()
    {
        //transform.position = mainCamera.transform.position;
        //cameraLeft = mainCamera.transform.position - mainCamera.transform.right;
        //cameraRight = mainCamera.transform.position + mainCamera.transform.right;

        //if (Input.GetKeyDown(KeyCode.R))
        //{
        //    Destroy(player);
        //    Destroy(Enemy);

        //    Instantiate(PlayerPrefab, new Vector2(-12, -3), transform.rotation);
        //    Instantiate(EnemyPrefab, new Vector2(14, 2.4f), transform.rotation);

        //    player = GameObject.Find("player(Clone)");
        //    Enemy = GameObject.Find("Enemy_Melee(Clone)");
        //}
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }    
    }
    
}
