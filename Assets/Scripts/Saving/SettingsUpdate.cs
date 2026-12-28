using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUpdate : MonoBehaviour
{
    public bool isMusic = false;

    private SaveManager saveManager;
    private Slider slider;
    private VolumeController volumeController;

    void Start()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();
        slider = GetComponent<Slider>();
        volumeController = GameObject.Find("MusicManager").GetComponent<VolumeController>();

        if (isMusic){
            slider.value = saveManager.state.musicVolume;
        } else {
            slider.value = saveManager.state.sfxVolume;
        }
    }

    public void VolumeChanged(){
        if (isMusic){
            saveManager.state.musicVolume = slider.value;

            //IN FOR TESTING! MUST BE REMOVED BEFORE RELEASE!
            /*saveManager.DeleteSaveFile();
            saveManager.state.wormCount = 9999;    // Grant worms for easier testing after save file delete*/
        } else {
            saveManager.state.sfxVolume = slider.value;
        }

        saveManager.Save();
        volumeController.ManualChange();
    }
}