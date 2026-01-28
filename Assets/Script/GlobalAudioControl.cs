using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalAudioControl : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            AudioListener.volume = isMuted ? 0f : 1f;
            Debug.Log(isMuted ? "Đã Tắt tiếng (Mute)" : "Đã Bật tiếng (Unmute)");
        }

    
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;
            AudioListener.pause = isPaused;
            Debug.Log(isPaused ? "Đã Tạm dừng âm thanh (Pause)" : "Đã Tiếp tục âm thanh (Resume)");
        }
    }
}