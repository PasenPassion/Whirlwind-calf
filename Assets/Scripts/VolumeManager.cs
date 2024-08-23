using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    //public Slider _musicSlider, _sfxSlider;
    public GameObject musicButton, sfxButton,shockButton;
    public static bool musicIsClose, sfxIsClose = false;
    public Sprite open, close;
    public void Awake()
    {
        //_musicSlider.value = AudioManager.Instance.musicSource.volume;
        //_sfxSlider.value = AudioManager.Instance.sfxSource.volume;
    }
    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();
    }
    public void ToggleSFX()
    {
        AudioManager.Instance.ToggleSFX();
    }
    //public void MusicVolume()
    //{
    //    AudioManager.Instance.MusicVolume(_musicSlider.value);
    //}
    //public void SFXVolume()
    //{
    //    AudioManager.Instance.SFXVolume(_sfxSlider.value);
    //}
    public void changeMusicSprite()
    {
        AudioManager.Instance.PlaySfx("icon");
        if (!musicIsClose)
        {
            musicButton.GetComponent<Image>().sprite = open;
            musicIsClose = !musicIsClose;
        }
        else
        {
            musicButton.GetComponent<Image>().sprite = close;
            musicIsClose = !musicIsClose;

        }
    }
    public void changeSFXSprite()
    {
        AudioManager.Instance.PlaySfx("icon");
        if (!sfxIsClose)
        {
            sfxButton.GetComponent<Image>().sprite = open;
            sfxIsClose = !sfxIsClose;
        }
        else
        {
            sfxButton.GetComponent<Image>().sprite = close;
            sfxIsClose = !sfxIsClose;

        }
    }
    public void changeShockSprite()
    {
        AudioManager.Instance.PlaySfx("icon");
        if (!sfxIsClose)
        {
            shockButton.GetComponent<Image>().sprite = open;
            sfxIsClose = !sfxIsClose;
        }
        else
        {
            shockButton.GetComponent<Image>().sprite = close;
            sfxIsClose = !sfxIsClose;

        }
    }
}
