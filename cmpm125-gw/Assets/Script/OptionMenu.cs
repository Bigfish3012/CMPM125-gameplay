using UnityEngine;
using UnityEngine.UI;
// Reference: https://www.youtube.com/watch?v=DX7HyN7oJjE
public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;

    private void Start()
    {
        if (musicSlider != null)
        {
            var mm = MusicManager.Instance;
            if (mm != null)
            {
                musicSlider.value = mm.GetVolume();
            }
            musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }
    }

    private void OnMusicVolumeChanged(float value)
    {
        var mm = MusicManager.Instance;
        if (mm != null)
        {
            mm.SetVolume(value);
        }
    }

    public void OnClickSong1()
    {
        var mm = MusicManager.Instance;
        if (mm != null)
        {
            mm.PlayTrack1();
        }
    }

    public void OnClickSong2()
    {
        var mm = MusicManager.Instance;
        if (mm != null)
        {
            mm.PlayTrack2();
        }
    }
}
