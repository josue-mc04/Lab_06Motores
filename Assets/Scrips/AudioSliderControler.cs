using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AudioSliderController : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text channelName;
    [SerializeField] private TMP_Text channelValue;
    [SerializeField] private AudioChannel channelData;

    private void Awake()
    {
        channelName.text = $"{channelValue.name.Split("AudioChannel")[0]} Volume";
    }
    private void OnEnable()
    {
        slider.onValueChanged.AddListener(channelData.UpdateMixerVolumeNormal);
        channelData.VolumeChanged += UpdateVolumeText;
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(channelData.UpdateMixerVolumeNormal);
        channelData.VolumeChanged -= UpdateVolumeText;
    }

    private void UpdateVolumeText(float volume)
    {
        channelValue.text = $"{(volume * 100).ToString("000")} %";
    }
}