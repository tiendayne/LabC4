using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement; // Thư viện để chuyển cảnh

public class IntroManager : MonoBehaviour
{
    public VideoPlayer introVideo;
    public string nextSceneName = "GameplayScene"; // Thay tên scene bạn muốn chuyển đến

    void Start()
    {
        // Đăng ký sự kiện: Khi video chạy hết tự động gọi hàm FinishIntro
        introVideo.loopPointReached += FinishIntro;
    }

    // Hàm thực hiện chuyển cảnh
    public void FinishIntro(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextSceneName);
    }

    // Hàm dành riêng cho nút Skip
    public void OnSkipButtonClick()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}