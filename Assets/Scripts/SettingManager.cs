using UnityEngine;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;

    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        musicSlider.value =
            PlayerPrefs.GetFloat("MusicVolume", 1f);

        sfxSlider.value =
            PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(
            "MusicVolume",
            value);

        AudioListener.volume = value;
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(
            "SFXVolume",
            value);
    }
}