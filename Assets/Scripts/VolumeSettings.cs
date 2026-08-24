using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Toggle musicToggle;
    [SerializeField] Toggle sfxToggle;

    private bool sfxMuted;
    private bool musicMuted;

    void Start()
    {
        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetSFXVolume();
            SetMusicVolume();
        }

        musicToggle.isOn = PlayerPrefs.GetInt("MusicMuted", 0) == 0;
        sfxToggle.isOn = PlayerPrefs.GetInt("SFXMuted", 0) == 0;

        musicSlider.interactable = musicToggle.isOn;
        sfxSlider.interactable = sfxToggle.isOn;

        if (!musicToggle.isOn)
            audioMixer.SetFloat("music", -80f);

        if (!sfxToggle.isOn)
            audioMixer.SetFloat("sfx", -80f);
    }

    public void MuteMusic(float musicVolume)
    {
        if (musicToggle.isOn)
        {
            musicMuted = false;
            LoadVolume();
            musicSlider.interactable = true;
        }
        else
        {
            musicMuted = true;
            audioMixer.SetFloat("music", -80f);
            musicSlider.interactable = false;
        }

        PlayerPrefs.SetInt("MusicMuted", musicMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void MuteSFX(float sfxVolume)
    {
        if (sfxToggle.isOn)
        {
            sfxMuted = false;
            LoadVolume();
            sfxSlider.interactable = true;
        }
        else
        {
            sfxMuted = true;
            audioMixer.SetFloat("sfx", -80f);
            sfxSlider.interactable = false;
        }

        PlayerPrefs.SetInt("SFXMuted", sfxMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        audioMixer.SetFloat("music", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume()
    {
        float volume = sfxSlider.value;
        audioMixer.SetFloat("sfx", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume");

        if (!musicMuted)
            SetMusicVolume();

        if (!sfxMuted)
            SetSFXVolume();
    }
}