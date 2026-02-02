using RenderHeads.Media.AVProVideo;


using UnityEngine;
using UnityEngine.Events;

public class Loading : MonoBehaviour
{
    [SerializeField] private MediaPlayer mediaPlayer;
    [SerializeField] private double startLoadTime;
    [SerializeField] private double waitLoadTime;
    private double progress;
    private double totalTime;
    private bool isLoaded = false;
    private bool isLoading = false;

    private UnityAction OnStartChange;
    private void Update()
    {
        if (((!isLoaded) && (progress < waitLoadTime)) || isLoaded)
        {
            progress += Time.deltaTime;
        }
        if ((progress >= startLoadTime) && (!isLoading))
        {
            isLoading = true;
            // ¿ªÊ¼ÇÐ»»
            OnStartChange?.Invoke();
        }

        if (progress > totalTime)
        {
            progress = totalTime;
            mediaPlayer.Control.Seek(progress);
            gameObject.SetActive(false);
            return;
        }
        mediaPlayer.Control.Seek(progress);
    }
    public void ShowLoading(UnityAction startChange)
    {
        totalTime = mediaPlayer.Info.GetDuration();
        progress = 0;
        isLoaded = false;
        isLoading = false;
        OnStartChange = startChange;

        gameObject.SetActive(true);
    }

    public void OnChanged()
    {
        isLoaded = true;
    }
}
