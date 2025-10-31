using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Audio;

[RequireComponent(typeof(VideoPlayer))]
public class VideoPlayerAudioSetup : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixerGroup audioMixerGroup;

    [Header("Auto-Setup")]
    [Tooltip("Si true, cherche automatiquement le Music group dans le MainAudioMixer")]
    [SerializeField] private bool autoFindMusicGroup = true;

    private VideoPlayer videoPlayer;
    private AudioSource audioSource;

    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        SetupAudio();
    }

    private void SetupAudio()
    {
        if (videoPlayer == null) return;
        
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;

        if (videoPlayer.controlledAudioTrackCount == 0)
        {
            videoPlayer.controlledAudioTrackCount = 1;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.volume = 1f;
        audioSource.playOnAwake = false;

        videoPlayer.SetTargetAudioSource(0, audioSource);

        if (autoFindMusicGroup && audioMixerGroup == null)
        {
            AudioMixer mainMixer = Resources.Load<AudioMixer>("MainAudioMixer");
            if (mainMixer != null)
            {
                AudioMixerGroup[] groups = mainMixer.FindMatchingGroups("Music");
                if (groups.Length > 0)
                {
                    audioMixerGroup = groups[0];
                }
            }
        }

        if (audioMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = audioMixerGroup;
            Debug.Log($"VideoPlayer connecte au groupe audio : {audioMixerGroup.name}");
        }
        else
        {
            Debug.LogWarning("AudioMixerGroup Music non trouve ! Assigner manuellement dans l'Inspector.");
        }
    }

    private void Update()
    {
        if (audioSource != null && audioSource.volume != 1f)
        {
            audioSource.volume = 1f;
        }
    }
}