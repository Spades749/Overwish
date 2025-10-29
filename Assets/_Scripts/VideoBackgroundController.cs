using UnityEngine;
using UnityEngine.Video;

public class VideoBackgroundController : MonoBehaviour
{
    [Header("Video Player")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Settings")]
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool loopVideo = true;
    [SerializeField] private float volume = 0.3f;

    private void Awake()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        if (videoPlayer != null)
        {
            videoPlayer.isLooping = loopVideo;
            videoPlayer.SetDirectAudioVolume(0, volume);
            videoPlayer.playOnAwake = false;

            // Preparer la video
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
    }

    private void OnEnable()
    {
        if (playOnEnable && videoPlayer != null && videoPlayer.isPrepared)
        {
            Play();
        }
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        Debug.Log("VideoBackground: Video prepared");

        if (playOnEnable && gameObject.activeInHierarchy)
        {
            Play();
        }
    }

    public void Play()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Play();
            Debug.Log("VideoBackground: Playing");
        }
    }

    public void Stop()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            Debug.Log("VideoBackground: Stopped");
        }
    }

    public void Pause()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Pause();
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (videoPlayer != null)
        {
            videoPlayer.SetDirectAudioVolume(0, volume);
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
        }
    }
}