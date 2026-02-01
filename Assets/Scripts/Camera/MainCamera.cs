using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    GameObject target;
    public float camSpeed = 4f;

    private Vector3 camOffset = new Vector3(0, 0, -10);

    private void Awake()
    {
        target = GameObject.FindWithTag("Player");

       transform.position = camOffset;
    }

    private void LateUpdate()
    {
        if(target.gameObject != null)
        {
            Vector3 camPos = target.transform.position + camOffset;
            transform.position = Vector3.Lerp(transform.position, camPos , camSpeed*Time.deltaTime);
        }
    }
}
