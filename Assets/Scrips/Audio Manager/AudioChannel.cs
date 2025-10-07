using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Audio Channel data", menuName = "ScriptableObjects/Audio/Audio Channel")]
public class AudioChannel : ScriptableObject
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string volumeKey;
    [SerializeField, Range(-80f, 20f)] private float volumeRangeDB;
    [SerializeField, Range(0f, 1f)] private float volumeRangeNormal;

    public event Action<float> VolumeChanged;

    private void OnEnable()
    {
        VolumeChanged += UpdateVolume;
    }

    private void OnDisable()
    {
        VolumeChanged -= UpdateVolume;
    }

    public void UpdateMixerVolumeNormal(float  newVolumeValue) 
    {
        volumeRangeNormal = newVolumeValue;
        VolumeChanged?.Invoke(volumeRangeNormal);
    }

    public void UpdateMixerVolumeDB() 
    {
        mixer.SetFloat(volumeKey, Mathf.Clamp(volumeRangeDB, -80f, 20f));
    }

    private void UpdateVolume(float value)
    {
        volumeRangeDB = ToDecibels(value);
        mixer.SetFloat(volumeKey, volumeRangeDB);
    }

    private float ToDecibels(float value)
    {
        // math.log10(float f) * 20f
        return Mathf.Clamp(math.log10(value) * 20f, -80f, 20f);
    }
}
