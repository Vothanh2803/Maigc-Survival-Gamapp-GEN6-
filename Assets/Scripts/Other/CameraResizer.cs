using UnityEngine;
using Cinemachine; // 1. Bắt buộc phải thêm thư viện này

public class CameraResizer : MonoBehaviour
{
    public float targetWidth = 10f; 

    void Awake()
    {
        ResizeCamera();
    }
    

    void ResizeCamera()
    {
        var vcam = GetComponent<CinemachineVirtualCamera>();

        if (vcam != null)
        {
            float screenAspect = (float)Screen.width / (float)Screen.height;

            vcam.m_Lens.OrthographicSize = (targetWidth / screenAspect) / 2f;
        }

    }
}