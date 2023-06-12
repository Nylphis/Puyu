using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SliderVolumeManager : MonoBehaviour
{
    [SerializeField] private Slider masterVolume;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private Slider soundVolume;
    
    [SerializeField] private Save volumeData;
    [SerializeField] private AudioMixer audioMixer;

    // Start is called before the first frame update
    void Awake()
    {
        masterVolume.value = volumeData.saveVolume.masterVolume;
        musicVolume.value = volumeData.saveVolume.musicVolume;
        soundVolume.value = volumeData.saveVolume.soundEffectsVolume;
        
        masterVolume.onValueChanged.AddListener(MasterVolumeChange);
        musicVolume.onValueChanged.AddListener(MusicVolumeChange);
        soundVolume.onValueChanged.AddListener(SFXVolumeChange);
        
        MasterVolumeChange(masterVolume.value);
        MusicVolumeChange(musicVolume.value);
        SFXVolumeChange(soundVolume.value);
    }

    private void MasterVolumeChange(float f)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(f / 100) * 20);
        volumeData.saveVolume.masterVolume = Mathf.RoundToInt(f);
    }

    private void MusicVolumeChange(float f)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(f / 100) * 20);
        volumeData.saveVolume.musicVolume = Mathf.RoundToInt(f);
    }

    private void SFXVolumeChange(float f)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(f / 100) * 20);
        volumeData.saveVolume.soundEffectsVolume = Mathf.RoundToInt(f);
    }
    
}
