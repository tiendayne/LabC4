using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video; // Thư viện bắt buộc

public class VideoEventHandler : MonoBehaviour
{
    public GameObject endUI; // Kéo cái Text thông báo vào đây
    private VideoPlayer vPlayer;

    void Start()
    {
        vPlayer = GetComponent<VideoPlayer>();

        // 1. Đăng ký sự kiện khi video đã load xong và sẵn sàng phát
        vPlayer.prepareCompleted += OnVideoPrepared;

        // 2. Đăng ký sự kiện khi video chạy hết (kết thúc)
        vPlayer.loopPointReached += OnVideoFinished;

        // Yêu cầu Video Player chuẩn bị trước
        vPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer source)
    {
        Debug.Log("Video đã chuẩn bị xong, sẵn sàng phát!");
    }

    void OnVideoFinished(VideoPlayer source)
    {
        Debug.Log("Sự kiện: Video đã chạy hết.");
        
        // Hiển thị UI thông báo
        if (endUI != null) endUI.SetActive(true);

        // Hoặc có thể chuyển Scene tại đây:
        // UnityEngine.SceneManagement.SceneManager.LoadScene("GameplayScene");
    }
}