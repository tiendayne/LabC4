using UnityEngine;

public class SoundTrigger : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Tự động tìm component AudioSource trên cùng Object này
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Nhấn Space để Play
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!audioSource.isPlaying) // Nếu nhạc đang không chạy thì mới phát
            {
                audioSource.Play();
                Debug.Log("Music Playing...");
            }
        }

        // Nhấn S để Stop
        if (Input.GetKeyDown(KeyCode.S))
        {
            audioSource.Stop();
            Debug.Log("Music Stopped.");
        }
    }
}