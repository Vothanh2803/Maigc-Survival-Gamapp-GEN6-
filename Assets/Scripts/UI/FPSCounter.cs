using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText; 
    [SerializeField] private float updateInterval = 0.5f; // Cập nhật mỗi 0.5s

    private int frames = 0;
    private float lastInterval; // Mốc thời gian lần cuối cập nhật

    void Start()
    {
        lastInterval = Time.realtimeSinceStartup;
        frames = 0;

        // Cài đặt game (Tùy chọn)
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        frames++; // Tăng số frame đã vẽ

        // Lấy thời gian thực hiện tại
        float timeNow = Time.realtimeSinceStartup;

        // Kiểm tra xem đã qua khoảng thời gian updateInterval chưa
        if (timeNow > lastInterval + updateInterval)
        {
            // Tính toán thời gian thực tế đã trôi qua giữa 2 lần cập nhật
            float timePassed = timeNow - lastInterval;

            // Tính FPS = Số frame vẽ được / Thời gian thực tế trôi qua
            float fps = frames / timePassed;

            // Hiển thị UI
            if (fpsText != null)
            {
                // {0:F1} nghĩa là lấy 1 số thập phân (VD: 60.1 FPS)
                fpsText.text = string.Format("{0:F1} FPS", fps);
                
                if (fps < 30) fpsText.color = Color.red;
                else if (fps < 50) fpsText.color = Color.yellow;
                else fpsText.color = Color.green;
            }

            // Reset lại frame và gán mốc thời gian mới
            frames = 0;
            lastInterval = timeNow;
        }
    }
}