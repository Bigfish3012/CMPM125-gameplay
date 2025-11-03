using UnityEngine;
using System.Collections;
using System.Collections.Generic;
//source from: https://www.youtube.com/watch?v=pyb3cKrj1ZE
public class Camera_follow : MonoBehaviour
{
    public Transform follow_target;
    public Vector3 camera_offset;
    void Start()
    {
        if (camera_offset == Vector3.zero && follow_target != null)
        {
            camera_offset = transform.position - follow_target.position;
        }
    }

    void LateUpdate()
    {
        Vector3 new_position = follow_target.transform.position + camera_offset;
        transform.position = new_position;
    }
}
