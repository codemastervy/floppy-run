using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPlayerController : MonoBehaviour
{
    public Button playButton;
    public GameObject videoPlayerContainer;
    public RawImage videoImage;
    public VideoPlayer videoPlayer;

    private void Start()
    {
        playButton.onClick.AddListener(PlayVideo);
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void PlayVideo()
    {
        playButton.gameObject.SetActive(false);
        videoPlayerContainer.SetActive(true);
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnVideoPrepared;
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        videoPlayer.prepareCompleted -= OnVideoPrepared;
        videoImage.texture = videoPlayer.texture;
        videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        vp.Stop();
        videoPlayerContainer.SetActive(false);
        playButton.gameObject.SetActive(true);
        // Add code to go back to a certain scene here
    }
}
