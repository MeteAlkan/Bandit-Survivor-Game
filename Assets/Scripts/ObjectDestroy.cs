using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectDestroy : MonoBehaviour
{
    public float destroyDistance;
    Transform player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (Mathf.Abs(transform.position.x - player.position.x) > destroyDistance)
        {
            if (gameObject.CompareTag("Enemy"))
                PrefabSpawner.banditNum--;
            
            Destroy(gameObject);
        }
    }
}
