using UnityEngine;
// source from: https://www.youtube.com/watch?v=BLfNP4Sc_iA
[DisallowMultipleComponent]
public class Billboard : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;

    void Awake() { if (!targetCamera) targetCamera = Camera.main; }
    void OnEnable() { if (!targetCamera) targetCamera = Camera.main; }

    void LateUpdate()
    {
        if (!targetCamera) return;
        Vector3 dir = transform.position - targetCamera.transform.position;
        if (dir.sqrMagnitude < 1e-6f) return;
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }
}
