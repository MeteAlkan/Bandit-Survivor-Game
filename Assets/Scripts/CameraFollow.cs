using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public bool camerafollow = true;
    public Vector3 offset;
    [SerializeField] Transform player;

    void Update()
    {
        if (camerafollow)
        {
            transform.position = new Vector3(player.position.x + offset.x, player.position.y + offset.y, offset.z);
        }
    }
}
